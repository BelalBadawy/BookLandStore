---
name: BookLand API Layer Skill
description: >
  Reference guide covering the Minimal API endpoint conventions, middleware
  pipeline order, rate limiting policies, authorization patterns, response
  result extension, OpenAPI configuration, and appsettings structure for
  BookLand.API. Use this skill whenever creating new endpoint groups, wiring
  middleware, or adding authorization to routes.
---

# BookLand.API — API Layer Skill

## 1. Project Overview

`BookLand.API` is the **entry-point host** targeting **.NET 10** (`Microsoft.NET.Sdk.Web`).  
It uses **Minimal APIs** (no MVC controllers) and references all three inner layers:

- `BookLand.Domain` — entity types
- `BookLand.Application` — CQRS commands, queries, DTOs, wrappers
- `BookLand.Infrastructure` — service registrations, identity, middleware

**Key NuGet packages:**

| Package                                   | Purpose                                   |
| ----------------------------------------- | ----------------------------------------- |
| `Asp.Versioning.Mvc.ApiExplorer`          | API versioning                            |
| `Microsoft.AspNetCore.OpenApi`            | Native OpenAPI document generation        |
| `Scalar.AspNetCore`                       | Scalar UI (dev-only API explorer)         |
| `Microsoft.AspNetCore.Mvc.NewtonsoftJson` | Available if Newtonsoft serializer needed |
| `Microsoft.EntityFrameworkCore.Tools`     | EF Core CLI tooling (migrations)          |

```
BookLand.API/
├── Program.cs                         ← service registration + pipeline
├── StartUp.cs                         ← CORS + API versioning helpers
├── GlobalUsings.cs
├── appsettings.json
├── appsettings.Development.json
├── Endpoints/
│   ├── AccountEndpoints.cs            ← login, refresh-token, forgot/reset password
│   ├── BannerEndpoints.cs
│   ├── CategoryEndpoints.cs
│   ├── MenuEndpoints.cs
│   ├── RoleEndpoints.cs
│   └── UserEndpoints.cs
├── Extensions/
│   ├── ResponseResultExtensions.cs    ← ToApiResult() helper
│   └── AuthorizationExtensions.cs     ← RequirePermissions() helper
├── Helpers/
│   ├── BearerSchemeTransformer.cs     ← OpenAPI Bearer scheme injector
│   └── SD.cs                          ← generic error message constant
├── Middlewares/
│   └── ErrorHandlingMiddleware.cs     ← global unhandled exception handler
└── wwwroot/
    ├── images/banners/
    └── images/products/
```

---

## 2. Global Usings

```csharp
global using Mapster;
global using Mediator;
global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.Extensions.DependencyInjection;
global using System.Data;
global using System.Reflection;
global using System.Text.Json;
global using BookLand.Infrastructure.Identity.Attributes;   // MustHavePermissionAttribute
global using BookLand.Infrastructure.Identity.Constants;    // AppPermission, AppService, AppFeature, AppAction
global using Asp.Versioning;
global using System.Net;
global using BookLand.Application.Dtos.Wrappers;            // IResponseWrapper, ResponseWrapper<T>
global using BookLand.Application.Dtos.Pagination;          // PagedFilterRequest, PagedResult<T>
```

---

## 3. Service Registration (`Program.cs`)

### 3.1 Builder Phase

```csharp
// OpenAPI — single document "v1" with Bearer security injected
builder.Services.AddOpenApi("v1", options =>
{
    options.AddDocumentTransformer((doc, ctx, ct) =>
        new BearerSchemeTransformer().TransformAsync(doc, ctx, ct));
});

// Rate limiting
builder.Services.AddRateLimiter(options => { ... });

// CORS
builder.Services.AddCorsAllowAll();   // from StartUp.cs

// HttpContext
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

// API versioning
builder.Services.AddApiVersioningConfig();  // from StartUp.cs

// Layer registrations
builder.Services.AddApplicationServices();           // Application layer
builder.Services.AddInfrastructureServices(config);  // Infrastructure layer
```

### 3.2 Middleware Pipeline (exact order — **must not change**)

```csharp
// 1. OpenAPI UI (dev only)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(o => o.AddPreferredSecuritySchemes("Bearer"));
}

// 2. HTTPS redirect
app.UseHttpsRedirection();

// 3. Global error handler (first custom middleware — catches everything below it)
app.UseMiddleware<ErrorHandlingMiddleware>();

// 4. User activity logger (logs all non-static requests)
app.UseMiddleware<UserActivityLoggingMiddleware>();

// 5. Routing
app.UseRouting();

// 6. Static files (wwwroot)
app.UseStaticFiles();

// 7. Rate limiting
app.UseRateLimiter();

// 8. CORS
app.UseCorsAllowAll();

// 9. Auth + Identity pipeline (internally: UseAuthentication → UseCurrentUser → UseAuthorization)
await app.UseInfrastructureAsync();

// 10. Endpoint mapping
app.MapAccountEndpoints();
app.MapCategoryEndpoints();
app.MapBannerEndpoints();
app.MapMenuEndpoints();
app.MapRoleEndpoints();
app.MapUserEndpoints();

app.Run();
```

> ⚠️ **Critical:** `ErrorHandlingMiddleware` must be registered **before** all other
> custom middleware so it can catch exceptions from every downstream component.
> `UseRouting()` must come **before** `UseRateLimiter()` and `UseCors()`.

---

## 4. Rate Limiting Policies

Two sliding-window policies defined in `Program.cs`:

| Policy name    | `PermitLimit` | `Window` | `QueueLimit` | Intended use                                                           |
| -------------- | ------------- | -------- | ------------ | ---------------------------------------------------------------------- |
| `"AuthPolicy"` | 10 requests   | 1 minute | 0            | Authentication endpoints (login, refresh-token, forgot/reset password) |
| `"ApiPolicy"`  | 100 requests  | 1 minute | 10           | General API endpoints (future use)                                     |

Rejection status code: **HTTP 429 Too Many Requests**.

Apply to an endpoint group:

```csharp
group.RequireRateLimiting("AuthPolicy");
// or per-endpoint:
endpoint.RequireRateLimiting("ApiPolicy");
```

---

## 5. API Versioning

Configured via `AddApiVersioningConfig()` in `StartUp.cs`:

- **Default version:** `v1.0`
- **Assume default when unspecified:** `true`
- **Report versions in headers:** `false`
- **URL group format:** `api/v{version:apiVersion}/...`

Every endpoint group uses the URL segment pattern:

```csharp
app.MapGroup("api/v{version:apiVersion}/banners").WithTags("Banners");
```

No version prefix is needed in individual route strings — it is provided by the group.

---

## 6. Endpoint File Convention

### 6.1 File Structure

Each feature gets a dedicated static class in `Endpoints/`:

```csharp
namespace BookLand.API.Endpoints  // or file-scoped namespace
{
    public static class MyFeatureEndpoints
    {
        public static IEndpointRouteBuilder MapMyFeatureEndpoints(
            this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("api/v{version:apiVersion}/myfeature")
                           .WithTags("MyFeature");

            // ... routes ...

            return app;
        }
    }
}
```

Register in `Program.cs`:

```csharp
app.MapMyFeatureEndpoints();
```

### 6.2 Complete CRUD Endpoint Template

```csharp
// Public GET — list
group.MapGet("/", async (ISender sender) =>
{
    var response = await sender.Send(new GetAllMyFeatureQuery());
    return response.ToApiResult();
}).AllowAnonymous()
  .Produces<IResponseWrapper<List<MyFeatureResponse>>>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

// Admin GET — list (protected)
group.MapGet("/admin", async (ISender sender) =>
{
    var response = await sender.Send(new GetAllMyFeatureAdminQuery());
    return response.ToApiResult();
}).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.MyFeature, AppAction.Read))
  .Produces<IResponseWrapper<List<MyFeatureResponse>>>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

// Public GET — paged
group.MapGet("/paged", async ([AsParameters] PagedFilterRequest request, ISender sender) =>
{
    var response = await sender.Send(new GetMyFeaturePagedQuery { PagedFilterRequest = request });
    return response.ToApiResult();
}).AllowAnonymous()
  .Produces<IResponseWrapper<PagedResult<MyFeatureResponse>>>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

// Public GET — by id
group.MapGet("/{id:int}", async (int id, ISender sender) =>
{
    var response = await sender.Send(new GetMyFeatureByIdQuery(id));
    return response.ToApiResult();
}).AllowAnonymous()
  .Produces<IResponseWrapper<MyFeatureResponse>>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

// Admin GET — by id
group.MapGet("/{id:int}/admin", async (int id, ISender sender) =>
{
    var response = await sender.Send(new GetMyFeatureByIdAdminQuery(id));
    return response.ToApiResult();
}).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.MyFeature, AppAction.Read))
  .Produces<IResponseWrapper<MyFeatureResponse>>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

// POST — create (JSON body)
group.MapPost("/", async (CreateMyFeatureCommand request, ISender sender) =>
{
    var response = await sender.Send(request);
    return response.ToApiResult();
}).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.MyFeature, AppAction.Create))
  .Produces<IResponseWrapper>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

// POST — create with file upload (multipart/form-data)
group.MapPost("/", async ([FromForm] CreateMyFeatureCommand request, ISender sender) =>
{
    var response = await sender.Send(request);
    return response.ToApiResult();
}).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.MyFeature, AppAction.Create))
  .DisableAntiforgery();   // ← required for [FromForm] in Minimal APIs

// PUT — update
group.MapPut("/", async (UpdateMyFeatureCommand request, ISender sender) =>
{
    var response = await sender.Send(request);
    return response.ToApiResult();
}).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.MyFeature, AppAction.Update))
  .Produces<IResponseWrapper>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

// DELETE
group.MapDelete("/{id:int}", async (int id, ISender sender) =>
{
    var response = await sender.Send(new DeleteMyFeatureCommand(id));
    return response.ToApiResult();
}).RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.MyFeature, AppAction.Delete))
  .Produces<IResponseWrapper>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);
```

---

## 7. `ToApiResult()` — Response Conversion

Defined in `Extensions/ResponseResultExtensions.cs`:

```csharp
public static IResult ToApiResult(
    this IResponseWrapper response,
    int? successCode = null,
    int? failureCode = null)
{
    var statusCode = response.Code;

    if (statusCode <= 0)
    {
        statusCode = response.IsSuccessful
            ? successCode ?? StatusCodes.Status200OK
            : failureCode ?? StatusCodes.Status400BadRequest;
    }

    return Results.Json(response, statusCode: statusCode);
}
```

**Usage patterns:**

```csharp
// Default: 200 on success, 400 on failure
return response.ToApiResult();

// Custom failure code (e.g. 404 for not-found queries)
return response.ToApiResult(failureCode: StatusCodes.Status404NotFound);

// Both codes explicit
return response.ToApiResult(
    successCode: StatusCodes.Status201Created,
    failureCode: StatusCodes.Status409Conflict);
```

> **Rule:** Always use `ToApiResult()` — never call `Results.Ok()` or `Results.BadRequest()`
> directly because they bypass the `IResponseWrapper` envelope.

---

## 8. Authorization Patterns

### 8.1 Single Permission (most common)

```csharp
.RequireAuthorization(AppPermission.NameFor(AppService.Website, AppFeature.Banners, AppAction.Create))
```

Produces the string: `"Permission.Website.Banners.Create"`

### 8.2 Multiple Permissions (Any / All) via Extension

Defined in `Extensions/AuthorizationExtensions.cs`:

```csharp
.RequirePermissions(
    PermissionOperator.Any,
    AppPermission.NameFor(AppService.Product, AppFeature.Categories, AppAction.Read),
    AppPermission.NameFor(AppService.Product, AppFeature.Categories, AppAction.Update)
)
```

Use `PermissionOperator.Any` (OR logic) or `PermissionOperator.All` (AND logic).

### 8.3 Open to Any Authenticated User

```csharp
// Require authentication but no specific permission
group.RequireAuthorization();
// or per-endpoint:
endpoint.RequireAuthorization();
```

### 8.4 Public / Anonymous

```csharp
.AllowAnonymous()
// or on the entire group:
group.AllowAnonymous();
```

### 8.5 Group-Level vs Endpoint-Level Auth

The following groups set **authentication baseline at group level**
and then **override per-endpoint** with specific permissions:

| Group        | Group-level               | Endpoint-level override                             |
| ------------ | ------------------------- | --------------------------------------------------- |
| `account`    | `.AllowAnonymous()`       | none (all anonymous)                                |
| `roles`      | `.RequireAuthorization()` | `.RequireAuthorization(Permission...)`              |
| `users`      | `.RequireAuthorization()` | `.RequireAuthorization(Permission...)`              |
| `banners`    | none                      | `.AllowAnonymous()` or `.RequireAuthorization(...)` |
| `categories` | none                      | `.AllowAnonymous()` or `.RequireAuthorization(...)` |
| `menus`      | none                      | `.AllowAnonymous()` or `.RequireAuthorization(...)` |

---

## 9. Input Binding Conventions

| Scenario                    | Binding attribute       | Notes                                       |
| --------------------------- | ----------------------- | ------------------------------------------- |
| JSON body (command)         | none — automatic        | `CreateCategoryCommand request`             |
| Multipart / file upload     | `[FromForm]`            | Also add `.DisableAntiforgery()`            |
| Query-string (paged filter) | `[AsParameters]`        | `[AsParameters] PagedFilterRequest request` |
| Route segment               | `:int` route constraint | `/{id:int}`                                 |
| Query-string (single param) | `[FromQuery]`           | `[FromQuery] string? type`                  |

---

## 10. Error Handling Middleware

`ErrorHandlingMiddleware` catches any unhandled exception from the pipeline and
maps it to a `ResponseWrapper.Fail(ex.Message, statusCode)` JSON response:

| Exception type                | HTTP status               |
| ----------------------------- | ------------------------- |
| `UnauthorizedAccessException` | 401 Unauthorized          |
| `KeyNotFoundException`        | 404 Not Found             |
| `InvalidOperationException`   | 400 Bad Request           |
| `TimeoutException`            | 408 Request Timeout       |
| `ArgumentException`           | 400 Bad Request           |
| _(any other)_                 | 500 Internal Server Error |

> **Important:** The middleware checks `context.Response.HasStarted` before writing.
> If the response has already started (streaming), it re-throws the exception instead
> of attempting to overwrite the body.

---

## 11. CORS

Configured in `StartUp.AddCorsAllowAll()` and applied via `UseCorsAllowAll()`:

- Policy name: `"AllowAll"`
- Allows: **any origin**, **any method**, **any header**

> For production, replace with a restrictive policy listing known origins.

---

## 12. OpenAPI / Scalar

- **Document name:** `"v1"`
- **UI:** Scalar (development only) at `/scalar/v1`
- **Security:** Bearer JWT scheme injected into every operation via `BearerSchemeTransformer`

`BearerSchemeTransformer` adds:

```json
"securitySchemes": {
  "Bearer": { "type": "http", "scheme": "bearer", "bearerFormat": "JWT" }
}
```

And appends the Bearer security requirement to **all** operations.

---

## 13. Existing Endpoint Groups — Route Reference

### Account (`/api/v1/account`) — Anonymous + `"AuthPolicy"` rate limit

| Method | Route              | Command/Query           | Auth      |
| ------ | ------------------ | ----------------------- | --------- |
| POST   | `/login`           | `GetTokenQuery`         | Anonymous |
| POST   | `/refresh-token`   | `GetRefreshTokenQuery`  | Anonymous |
| POST   | `/forgot-password` | `ForgotPasswordCommand` | Anonymous |
| POST   | `/reset-password`  | `ResetPasswordCommand`  | Anonymous |

### Banners (`/api/v1/banners`)

| Method | Route              | Command/Query               | Auth           |
| ------ | ------------------ | --------------------------- | -------------- |
| GET    | `/`                | `GetAllBannersQuery`        | Anonymous      |
| GET    | `/{id:int}`        | `GetBannerByIdQuery`        | Anonymous      |
| GET    | `/paged`           | `GetBannersPagedQuery`      | Anonymous      |
| GET    | `/admin`           | `GetAllBannersAdminQuery`   | Banners.Read   |
| GET    | `/{id:int}/admin`  | `GetBannerByIdAdminQuery`   | Banners.Read   |
| GET    | `/paged/admin`     | `GetBannersPagedAdminQuery` | Banners.Read   |
| POST   | `/` (`[FromForm]`) | `CreateBannerCommand`       | Banners.Create |
| PUT    | `/` (`[FromForm]`) | `UpdateBannerCommand`       | Banners.Update |
| DELETE | `/{id:int}`        | `DeleteBannerCommand`       | Banners.Delete |

### Categories (`/api/v1/categories`)

| Method | Route             | Command/Query                  | Auth                                 |
| ------ | ----------------- | ------------------------------ | ------------------------------------ |
| GET    | `/`               | `GetAllCategoriesQuery`        | Anonymous                            |
| GET    | `/admin`          | `GetAllCategoriesAdminQuery`   | Categories.Read                      |
| GET    | `/for-list`       | `GetAllCategoriesForListQuery` | Anonymous                            |
| GET    | `/paged`          | `GetCategoriesPagedQuery`      | Anonymous                            |
| GET    | `/paged/admin`    | `GetCategoriesPagedAdminQuery` | Categories.Read                      |
| GET    | `/{id:int}`       | `GetCategoryByIdQuery`         | Anonymous                            |
| GET    | `/{id:int}/admin` | `GetCategoryByIdAdminQuery`    | Categories.Read OR Categories.Update |
| POST   | `/`               | `CreateCategoryCommand`        | Categories.Create                    |
| PUT    | `/`               | `UpdateCategoryCommand`        | Categories.Update                    |
| DELETE | `/{id:int}`       | `DeleteCategoryCommand`        | Categories.Delete                    |

### Menus (`/api/v1/menus`)

| Method | Route           | Command/Query                   | Auth         |
| ------ | --------------- | ------------------------------- | ------------ |
| GET    | `/` (`?type=`)  | `GetAllByTypeQuery`             | Anonymous    |
| GET    | `/for-list`     | `GetAllMenusForListByTypeQuery` | Menus.Read   |
| GET    | `/{menuId:int}` | `GetMenuByIdQuery`              | Menus.Read   |
| POST   | `/`             | `CreateMenuCommand`             | Menus.Create |
| PUT    | `/`             | `UpdateMenuCommand`             | Menus.Update |
| DELETE | `/{menuId:int}` | `DeleteMenuCommand`             | Menus.Delete |

### Roles (`/api/v1/roles`) — group requires authentication

| Method | Route                       | Command/Query                  | Auth         |
| ------ | --------------------------- | ------------------------------ | ------------ |
| POST   | `/`                         | `CreateRoleCommand`            | Roles.Create |
| GET    | `/all`                      | `GetRolesQuery`                | Roles.Read   |
| GET    | `/{roleId:int}`             | `GetRoleByIdQuery`             | Roles.Read   |
| PUT    | `/`                         | `UpdateRoleCommand`            | Roles.Update |
| DELETE | `/{roleId:int}`             | `DeleteRoleCommand`            | Roles.Delete |
| GET    | `/permissions/{roleId:int}` | `GetPermissionsQuery`          | Roles.Read   |
| PUT    | `/update-permissions`       | `UpdateRolePermissionsCommand` | Roles.Update |

### Users (`/api/v1/users`) — group requires authentication

| Method | Route                 | Command/Query               | Auth         |
| ------ | --------------------- | --------------------------- | ------------ |
| POST   | `/register`           | `UserRegistrationCommand`   | Users.Create |
| GET    | `/{userId:int}`       | `GetUserByIdQuery`          | Users.Read   |
| GET    | `/all`                | `GetAllUsersQuery`          | Users.Read   |
| GET    | `/paged-list`         | `GetUsersPagedQuery`        | Users.Read   |
| PUT    | `/update`             | `UpdateUserCommand`         | Users.Update |
| PUT    | `/change-password`    | `ChangeUserPasswordCommand` | Users.Update |
| PUT    | `/change-status`      | `ChangeUserStatusCommand`   | Users.Update |
| PUT    | `/user-roles`         | `UpdateUserRolesCommand`    | Users.Update |
| GET    | `/roles/{userId:int}` | `GetUserRolesQuery`         | Users.Read   |

---

## 14. `appsettings.json` Structure

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=BookLandDb;..."
  },
  "JwtConfiguration": {
    "Secret": "...",
    "Issuer": "BookLandAppIssuer",
    "Audience": "BookLandAppAudience",
    "TokenExpiryInMunites": 30,
    "RefreshTokenExpiryInDays": 1
  },
  "CacheConfiguration": {
    "AbsoluteExpirationInHours": 1,
    "SlidingExpirationInMinutes": 30
  },
  "EmailConfiguration": {
    "Port": 587,
    "Host": "smtp.ethereal.email",
    "Email": "...",
    "password": "...",
    "DisplayName": "...",
    "EnableSsl": false
  },
  "EnableAuditLog": true,
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

---

## 15. Adding a New Feature Endpoint — Step-by-Step

1. **Create** `Endpoints/MyFeatureEndpoints.cs`
2. **Namespace**: `BookLand.API.Endpoints` (or file-scoped)
3. **Group route**: `"api/v{version:apiVersion}/myfeature"` with `.WithTags("MyFeature")`
4. **Map routes** using the templates in §6.2
5. **Apply auth** with `AppPermission.NameFor(AppService.X, AppFeature.Y, AppAction.Z)`
6. **Add `.Produces<>()`** annotations for OpenAPI
7. **Add `.DisableAntiforgery()`** on any endpoint using `[FromForm]`
8. **Register** in `Program.cs`: `app.MapMyFeatureEndpoints();`

### Authorization Decision Table

| Endpoint type                        | Pattern                                                                     |
| ------------------------------------ | --------------------------------------------------------------------------- |
| Public read (storefront)             | `.AllowAnonymous()`                                                         |
| Admin read                           | `.RequireAuthorization(Permission...Read)`                                  |
| Create                               | `.RequireAuthorization(Permission...Create)`                                |
| Update                               | `.RequireAuthorization(Permission...Update)`                                |
| Delete                               | `.RequireAuthorization(Permission...Delete)`                                |
| Edit-form load (need read OR update) | `.RequirePermissions(PermissionOperator.Any, ...Read, ...Update)`           |
| Identity management                  | `.RequireAuthorization()` at group level + specific permission per endpoint |

---

## 16. Namespace Conventions

| Folder              | Namespace                 |
| ------------------- | ------------------------- |
| `Endpoints/`        | `BookLand.API.Endpoints`  |
| `Extensions/`       | `BookLand.API.Extensions` |
| `Helpers/`          | `BookLand.API.Helpers`    |
| `Middlewares/`      | `BookLand.API`            |
| Root (`StartUp.cs`) | `BookLand.API`            |
