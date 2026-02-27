---
name: aspnetcore-api-layer
description: >
  Reference guide covering the Minimal API endpoint conventions, middleware
  pipeline order, rate limiting policies, authorization patterns, response result
  extension, OpenAPI configuration, and appsettings structure for the API layer of
  any ASP.NET Core (.NET 10+) Clean Architecture project.
  Use this skill whenever creating new endpoint groups, wiring middleware, adding
  authorization to routes, or scaffolding the host project. Trigger this skill for
  any request involving the words "API layer", "Minimal API", "endpoint", "MapGroup",
  "route", "middleware pipeline", "rate limiting", "CORS", "OpenAPI", "Scalar",
  "ToApiResult", "RequireAuthorization", "AllowAnonymous", "Program.cs",
  "appsettings", or "ISender" — even if the user doesn't explicitly ask for a skill.
  Always use this skill before writing any API-layer class so conventions are applied
  from the very first line of code.
---

# ASP.NET Core — API Layer Skill

## 1. Project Overview

`{Project}.API` is the **entry-point host** targeting **.NET 10** (`Microsoft.NET.Sdk.Web`).  
It uses **Minimal APIs** (no MVC controllers) and references all three inner layers:

- `{Project}.Domain` — entity types
- `{Project}.Application` — CQRS commands, queries, DTOs, wrappers
- `{Project}.Infrastructure` — service registrations, identity, middleware

Substitute `{Project}` with your actual solution name throughout (e.g., `MyApp`).

**Key NuGet packages:**

| Package                                   | Purpose                                    |
| ----------------------------------------- | ------------------------------------------ |
| `Asp.Versioning.Mvc.ApiExplorer`          | API versioning                             |
| `Microsoft.AspNetCore.OpenApi`            | Native OpenAPI document generation         |
| `Scalar.AspNetCore`                       | Scalar UI (dev-only API explorer)          |
| `Microsoft.AspNetCore.Mvc.NewtonsoftJson` | Available if Newtonsoft serializer needed  |
| `Microsoft.EntityFrameworkCore.Tools`     | EF Core CLI tooling (migrations)           |

```
{Project}.API/
├── Program.cs                         ← service registration + pipeline
├── StartUp.cs                         ← CORS + API versioning helpers
├── GlobalUsings.cs
├── appsettings.json
├── appsettings.Development.json
├── Endpoints/
│   ├── AccountEndpoints.cs            ← login, refresh-token, forgot/reset password
│   └── (one file per domain feature)
├── Extensions/
│   ├── ResponseResultExtensions.cs    ← ToApiResult() helper
│   └── AuthorizationExtensions.cs     ← RequirePermissions() helper
├── Helpers/
│   ├── BearerSchemeTransformer.cs     ← OpenAPI Bearer scheme injector
│   └── SD.cs                          ← generic error message constant
├── Middlewares/
│   └── ErrorHandlingMiddleware.cs     ← global unhandled exception handler
└── wwwroot/
    └── images/                        ← static file storage root
```

---

## 2. Global Usings

Declared **once** in `GlobalUsings.cs`. Never repeat in individual files:

```csharp
global using Mapster;
global using Mediator;
global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.Extensions.DependencyInjection;
global using System.Data;
global using System.Reflection;
global using System.Text.Json;
global using {Project}.Infrastructure.Identity.Attributes;   // MustHavePermissionAttribute
global using {Project}.Infrastructure.Identity.Constants;    // AppPermission, AppService, AppFeature, AppAction
global using Asp.Versioning;
global using System.Net;
global using {Project}.Application.Dtos.Wrappers;            // IResponseWrapper, ResponseWrapper<T>
global using {Project}.Application.Dtos.Pagination;          // PagedFilterRequest, PagedResult<T>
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
builder.Services.AddRateLimiter(options => { /* see §4 */ });

// CORS
builder.Services.AddCorsAllowAll();          // from StartUp.cs

// HttpContext
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

// API versioning
builder.Services.AddApiVersioningConfig();   // from StartUp.cs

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

// 3. Global error handler — must be first custom middleware to catch everything below
app.UseMiddleware<ErrorHandlingMiddleware>();

// 4. User activity logger
app.UseMiddleware<UserActivityLoggingMiddleware>();

// 5. Routing
app.UseRouting();

// 6. Static files (wwwroot)
app.UseStaticFiles();

// 7. Rate limiting
app.UseRateLimiter();

// 8. CORS
app.UseCorsAllowAll();

// 9. Auth + Identity pipeline (UseAuthentication → UseCurrentUser → UseAuthorization)
await app.UseInfrastructureAsync();

// 10. Endpoint mapping — register each feature group here
app.MapAccountEndpoints();
// app.Map{FeatureName}Endpoints();  ← add one line per feature

app.Run();
```

> ⚠️ **Critical:** `ErrorHandlingMiddleware` must be registered **before** all other
> custom middleware so it catches exceptions from every downstream component.
> `UseRouting()` must come **before** `UseRateLimiter()` and `UseCors()`.

---

## 4. Rate Limiting Policies

Two sliding-window policies defined in `Program.cs`:

| Policy name    | `PermitLimit` | `Window`  | `QueueLimit` | Intended use                                                            |
| -------------- | ------------- | --------- | ------------ | ----------------------------------------------------------------------- |
| `"AuthPolicy"` | 10 requests   | 1 minute  | 0            | Authentication endpoints (login, refresh-token, forgot/reset password)  |
| `"ApiPolicy"`  | 100 requests  | 1 minute  | 10           | General API endpoints                                                   |

Rejection status code: **HTTP 429 Too Many Requests**.

```csharp
// Apply to a group:
group.RequireRateLimiting("AuthPolicy");

// Apply to a single endpoint:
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
app.MapGroup("api/v{version:apiVersion}/{featurename}").WithTags("{FeatureName}");
```

No version prefix is needed in individual route strings — it is provided by the group.

---

## 6. Endpoint File Convention

### 6.1 File Structure

Each feature gets a dedicated **static class** in `Endpoints/`:

```csharp
namespace {Project}.API.Endpoints
{
    public static class {FeatureName}Endpoints
    {
        public static IEndpointRouteBuilder Map{FeatureName}Endpoints(
            this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("api/v{version:apiVersion}/{featurename}")
                           .WithTags("{FeatureName}");

            // ... routes ...

            return app;
        }
    }
}
```

Register in `Program.cs`:

```csharp
app.Map{FeatureName}Endpoints();
```

### 6.2 Complete CRUD Endpoint Template

Copy and substitute `{FeatureName}`, `{featurename}`, `AppService.X`, `AppFeature.Y`:

```csharp
// ── Public GET — list ────────────────────────────────────────────────────────
group.MapGet("/", async (ISender sender) =>
{
    var response = await sender.Send(new GetAll{FeatureName}Query());
    return response.ToApiResult();
}).AllowAnonymous()
  .Produces<IResponseWrapper<List<{FeatureName}Response>>>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

// ── Admin GET — list ─────────────────────────────────────────────────────────
group.MapGet("/admin", async (ISender sender) =>
{
    var response = await sender.Send(new GetAll{FeatureName}AdminQuery());
    return response.ToApiResult();
}).RequireAuthorization(AppPermission.NameFor(AppService.App, AppFeature.{FeatureName}, AppAction.Read))
  .Produces<IResponseWrapper<List<{FeatureName}Response>>>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

// ── Public GET — paged ───────────────────────────────────────────────────────
group.MapGet("/paged", async ([AsParameters] PagedFilterRequest request, ISender sender) =>
{
    var response = await sender.Send(new Get{FeatureName}PagedQuery { PagedFilterRequest = request });
    return response.ToApiResult();
}).AllowAnonymous()
  .Produces<IResponseWrapper<PagedResult<{FeatureName}Response>>>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

// ── Admin GET — paged ────────────────────────────────────────────────────────
group.MapGet("/paged/admin", async ([AsParameters] PagedFilterRequest request, ISender sender) =>
{
    var response = await sender.Send(new Get{FeatureName}PagedAdminQuery { PagedFilterRequest = request });
    return response.ToApiResult();
}).RequireAuthorization(AppPermission.NameFor(AppService.App, AppFeature.{FeatureName}, AppAction.Read))
  .Produces<IResponseWrapper<PagedResult<{FeatureName}Response>>>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

// ── Public GET — by id ───────────────────────────────────────────────────────
group.MapGet("/{id:int}", async (int id, ISender sender) =>
{
    var response = await sender.Send(new Get{FeatureName}ByIdQuery(id));
    return response.ToApiResult();
}).AllowAnonymous()
  .Produces<IResponseWrapper<{FeatureName}Response>>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status404NotFound);

// ── Admin GET — by id ────────────────────────────────────────────────────────
group.MapGet("/{id:int}/admin", async (int id, ISender sender) =>
{
    var response = await sender.Send(new Get{FeatureName}ByIdAdminQuery(id));
    return response.ToApiResult();
}).RequireAuthorization(AppPermission.NameFor(AppService.App, AppFeature.{FeatureName}, AppAction.Read))
  .Produces<IResponseWrapper<{FeatureName}Response>>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status404NotFound);

// ── POST — create (JSON body) ────────────────────────────────────────────────
group.MapPost("/", async (Create{FeatureName}Command request, ISender sender) =>
{
    var response = await sender.Send(request);
    return response.ToApiResult();
}).RequireAuthorization(AppPermission.NameFor(AppService.App, AppFeature.{FeatureName}, AppAction.Create))
  .Produces<IResponseWrapper>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

// ── POST — create with file upload (multipart/form-data) ─────────────────────
group.MapPost("/", async ([FromForm] Create{FeatureName}Command request, ISender sender) =>
{
    var response = await sender.Send(request);
    return response.ToApiResult();
}).RequireAuthorization(AppPermission.NameFor(AppService.App, AppFeature.{FeatureName}, AppAction.Create))
  .DisableAntiforgery()   // required for [FromForm] in Minimal APIs
  .Produces<IResponseWrapper>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

// ── PUT — update ─────────────────────────────────────────────────────────────
group.MapPut("/", async (Update{FeatureName}Command request, ISender sender) =>
{
    var response = await sender.Send(request);
    return response.ToApiResult();
}).RequireAuthorization(AppPermission.NameFor(AppService.App, AppFeature.{FeatureName}, AppAction.Update))
  .Produces<IResponseWrapper>(StatusCodes.Status200OK)
  .Produces<IResponseWrapper>(StatusCodes.Status400BadRequest);

// ── DELETE ───────────────────────────────────────────────────────────────────
group.MapDelete("/{id:int}", async (int id, ISender sender) =>
{
    var response = await sender.Send(new Delete{FeatureName}Command(id));
    return response.ToApiResult();
}).RequireAuthorization(AppPermission.NameFor(AppService.App, AppFeature.{FeatureName}, AppAction.Delete))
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
.RequireAuthorization(AppPermission.NameFor(AppService.App, AppFeature.{FeatureName}, AppAction.Create))
// Produces the string: "Permission.App.{FeatureName}.Create"
```

### 8.2 Multiple Permissions (Any / All) via Extension

Defined in `Extensions/AuthorizationExtensions.cs`:

```csharp
.RequirePermissions(
    PermissionOperator.Any,   // OR logic — use PermissionOperator.All for AND
    AppPermission.NameFor(AppService.App, AppFeature.{FeatureName}, AppAction.Read),
    AppPermission.NameFor(AppService.App, AppFeature.{FeatureName}, AppAction.Update)
)
```

### 8.3 Open to Any Authenticated User

```csharp
group.RequireAuthorization();      // group-level baseline
endpoint.RequireAuthorization();   // or per-endpoint
```

### 8.4 Public / Anonymous

```csharp
.AllowAnonymous()
group.AllowAnonymous();   // entire group is public
```

### 8.5 Authorization Decision Table

| Endpoint type                          | Pattern                                                                      |
| -------------------------------------- | ---------------------------------------------------------------------------- |
| Public read (storefront)               | `.AllowAnonymous()`                                                          |
| Admin read                             | `.RequireAuthorization(Permission...Read)`                                   |
| Create                                 | `.RequireAuthorization(Permission...Create)`                                 |
| Update                                 | `.RequireAuthorization(Permission...Update)`                                 |
| Delete                                 | `.RequireAuthorization(Permission...Delete)`                                 |
| Edit-form load (need Read OR Update)   | `.RequirePermissions(PermissionOperator.Any, ...Read, ...Update)`            |
| Identity management group              | `.RequireAuthorization()` at group level + specific permission per endpoint  |
| Authentication endpoints               | `.AllowAnonymous()` at group level + `"AuthPolicy"` rate limit               |

---

## 9. Input Binding Conventions

| Scenario                    | Binding attribute    | Notes                                        |
| --------------------------- | -------------------- | -------------------------------------------- |
| JSON body (command)         | none — automatic     | `Create{FeatureName}Command request`         |
| Multipart / file upload     | `[FromForm]`         | Also add `.DisableAntiforgery()`             |
| Query-string (paged filter) | `[AsParameters]`     | `[AsParameters] PagedFilterRequest request`  |
| Route segment               | `:int` constraint    | `/{id:int}`                                  |
| Query-string (single param) | `[FromQuery]`        | `[FromQuery] string? type`                   |

---

## 10. Error Handling Middleware

`ErrorHandlingMiddleware` catches any unhandled exception and maps it to a
`ResponseWrapper.Fail(ex.Message, statusCode)` JSON response:

| Exception type                 | HTTP status                |
| ------------------------------ | -------------------------- |
| `UnauthorizedAccessException`  | 401 Unauthorized           |
| `KeyNotFoundException`         | 404 Not Found              |
| `InvalidOperationException`    | 400 Bad Request            |
| `TimeoutException`             | 408 Request Timeout        |
| `ArgumentException`            | 400 Bad Request            |
| _(any other)_                  | 500 Internal Server Error  |

> The middleware checks `context.Response.HasStarted` before writing.
> If the response has already started (streaming), it re-throws instead of
> overwriting the body.

---

## 11. CORS

Configured in `StartUp.AddCorsAllowAll()` / `UseCorsAllowAll()`:

- Policy name: `"AllowAll"`
- Allows: **any origin**, **any method**, **any header**

> For production, replace with a restrictive policy listing known origins.

---

## 12. OpenAPI / Scalar

- **Document name:** `"v1"`
- **UI:** Scalar (development only) at `/scalar/v1`
- **Security:** Bearer JWT scheme injected into every operation via `BearerSchemeTransformer`

`BearerSchemeTransformer` adds to every operation:

```json
"securitySchemes": {
  "Bearer": { "type": "http", "scheme": "bearer", "bearerFormat": "JWT" }
}
```

---

## 13. Account Endpoints (Scaffold for Every Project)

`AccountEndpoints.cs` handles auth flows. Always add `"AuthPolicy"` rate limiting:

```csharp
var group = app.MapGroup("api/v{version:apiVersion}/account")
               .WithTags("Account")
               .AllowAnonymous()
               .RequireRateLimiting("AuthPolicy");
```

| Method | Route              | Command/Query           |
| ------ | ------------------ | ----------------------- |
| POST   | `/login`           | `GetTokenQuery`         |
| POST   | `/refresh-token`   | `GetRefreshTokenQuery`  |
| POST   | `/forgot-password` | `ForgotPasswordCommand` |
| POST   | `/reset-password`  | `ResetPasswordCommand`  |

---

## 14. `appsettings.json` Structure

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database={Project}Db;Trusted_Connection=True;..."
  },
  "JwtConfiguration": {
    "Secret": "your-secret-key-min-32-chars",
    "Issuer": "{Project}Issuer",
    "Audience": "{Project}Audience",
    "TokenExpiryInMinutes": 30,
    "RefreshTokenExpiryInDays": 1
  },
  "CacheConfiguration": {
    "AbsoluteExpirationInHours": 1,
    "SlidingExpirationInMinutes": 30
  },
  "EmailConfiguration": {
    "Port": 587,
    "Host": "smtp.example.com",
    "Email": "noreply@example.com",
    "Password": "...",
    "DisplayName": "{ProjectName}",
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

> **Note:** `TokenExpiryInMinutes` — the original codebase had a typo (`TokenExpiryInMunites`).
> Use the corrected spelling in all new projects.

---

## 15. Adding a New Feature Endpoint — Step-by-Step

```
[ ] Create Endpoints/{FeatureName}Endpoints.cs
[ ] Namespace: {Project}.API.Endpoints
[ ] Group route: "api/v{version:apiVersion}/{featurename}" + .WithTags("{FeatureName}")
[ ] Map routes using the templates in §6.2
    [ ] Public GET /          → AllowAnonymous
    [ ] Public GET /{id:int}  → AllowAnonymous, failureCode 404
    [ ] Public GET /paged     → AllowAnonymous
    [ ] Admin GET /admin      → Permission...Read
    [ ] Admin GET /paged/admin→ Permission...Read
    [ ] POST /                → Permission...Create
    [ ] PUT /                 → Permission...Update
    [ ] DELETE /{id:int}      → Permission...Delete
[ ] Add .DisableAntiforgery() on any [FromForm] endpoint
[ ] Add .Produces<>() annotations on every route for OpenAPI
[ ] Register in Program.cs: app.Map{FeatureName}Endpoints();
```

---

## 16. Namespace Conventions

| Folder               | Namespace                  |
| -------------------- | -------------------------- |
| `Endpoints/`         | `{Project}.API.Endpoints`  |
| `Extensions/`        | `{Project}.API.Extensions` |
| `Helpers/`           | `{Project}.API.Helpers`    |
| `Middlewares/`       | `{Project}.API`            |
| Root (`StartUp.cs`)  | `{Project}.API`            |
