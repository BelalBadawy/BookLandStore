---
name: BookLand Application Layer Skill
description: >
  Reference guide covering the design patterns, conventions, interfaces, DTOs,
  pipeline behaviors, caching strategy, mapping configuration, and feature
  folder structure used throughout BookLand.Application.
  Use this skill whenever creating, modifying, or reviewing commands, queries,
  validators, response models, or any application-layer service contract.
---

# BookLand.Application — Application Layer Skill

## 1. Project Overview

`BookLand.Application` is the **CQRS + mediator** orchestration layer targeting **.NET 10**.
It sits between the Domain and Infrastructure layers, depending on:

- `BookLand.Domain` — entities and domain contracts
- **Mediator** (source-generator variant) — mediator/CQRS dispatching
- **FluentValidation** — command/query validation
- **Mapster** — object-to-object mapping
- **Microsoft.EntityFrameworkCore** — `DbSet<>` / `AsNoTracking` / LINQ extension methods
- **Microsoft.AspNetCore.Http** — `IFormFile`, `StatusCodes`

```
BookLand.Application/
├── BookLand.Application.csproj
├── GlobalUsings.cs
├── ServiceCollectionExtensions.cs
├── Behaviors/
│   └── ValidationPipelineBehavior.cs
├── Dtos/
│   ├── Cache/         CacheConfiguration.cs
│   ├── Common/        SD.cs
│   ├── Email/         EmailConfiguration.cs · SendEmailDto.cs
│   ├── JWT/           JwtConfiguration.cs
│   ├── Pagination/    PagedFilterRequest.cs · PagedFilterValidator.cs · PagedResult.cs
│   └── Wrappers/      ResponseWrapper.cs
├── Enums/
│   └── AppEnums.cs
├── Features/
│   ├── Banners/       BannerCacheKeys · BannerMappingConfig · Commands/ · Queries/
│   ├── Categories/    CategoryCacheKeys · Commands/ · Events/ · Queries/
│   ├── Menus/         MenuCacheKeys · MenuMappingConfig · Commands/ · Events/ · Queries/
│   ├── Roles/         IRoleService · Commands/ · Queries/ + response/viewmodel files
│   ├── Token/         ITokenService · Queries/
│   └── Users/         IUserService · Commands/ · Queries/ · Models/
└── Interfaces/
    └── Common/        (10 interfaces — see §4)
```

---

## 2. Global Usings

Declared once in `GlobalUsings.cs` — do **not** repeat in individual files:

```csharp
global using FluentValidation;
global using Mediator;
global using BookLand.Application.Interfaces.Common;
global using System.Security.Claims;
global using BookLand.Application.Dtos.Wrappers;
global using BookLand.Application.Dtos.Email;
global using BookLand.Domain.Entities;
global using Mapster;
global using Microsoft.EntityFrameworkCore;
global using System.Collections.Generic;
```

> **Rule:** Add explicit `using` only for namespaces NOT in the global list.
> Common additions needed: `BookLand.Domain.Enums`, `BookLand.Application.Dtos.Pagination`,
> `Microsoft.AspNetCore.Http`, `Microsoft.Extensions.Logging`.

---

## 3. Service Registration

`ServiceCollectionExtensions.AddApplicationServices()` (called from the host project) registers:

| Service                        | How                                                                                 |
| ------------------------------ | ----------------------------------------------------------------------------------- |
| **FluentValidation**           | `AddValidatorsFromAssembly` — scans all `AbstractValidator<T>` in the assembly      |
| **Mediator**                   | `AddMediator` scoped, namespace `BookLand.Application`                              |
| **ValidationPipelineBehavior** | `AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehavior<,>))` |
| **Mapster**                    | `AddMapster()` — discovers all `IRegister` classes automatically                    |

---

## 4. Core Interfaces (`Interfaces/Common/`)

### 4.1 `IApplicationDbContext`

The single database abstraction used by all handlers:

```csharp
public interface IApplicationDbContext
{
    Task StartTransaction(CancellationToken ct = default);
    Task CommitTransaction(CancellationToken ct = default);
    Task RollbackTransaction(CancellationToken ct = default);

    Task<int> SaveChangesAsync(CancellationToken ct = default);

    DbSet<Menu>            Menus            { get; }
    DbSet<Category>        Categories       { get; }
    DbSet<Banner>          Banners          { get; }
    DbSet<AuditTrail>      AuditTrails      { get; }
    DbSet<LogUserActivity> LogUserActivities{ get; }
    DbSet<OutboxMessage>   OutboxMessages   { get; }

    void AddOutboxMessage<TNotification>(TNotification notification) where TNotification : class;
}
```

> **Rule:** When a new entity is added to the domain, add a corresponding
> `DbSet<NewEntity>` property to `IApplicationDbContext`.

### 4.2 `ICurrentUserService`

```csharp
public interface ICurrentUserService
{
    ClaimsPrincipal? User { get; }
    string Name { get; }
    int? GetUserId();
    string GetUserEmail();
    bool IsAuthenticated();
    IList<string> GetRoles();
    IList<Claim> GetClaims();
    bool HasRole(string roleName);
    bool HasClaim(string claimType, string value);
    void SetCurrentUser(ClaimsPrincipal principal);
}
```

### 4.3 `ICacheService`

```csharp
public interface ICacheService
{
    bool TryGet<T>(string cacheKey, out T value);
    T    Set<T>(string cacheKey, T value);
    void Remove(string cacheKey);
}
```

### 4.4 `ICacheAbleMediatorQuery`

Marker interface for queries that support cacheable behaviour:

```csharp
public interface ICacheAbleMediatorQuery
{
    bool      BypassCache        { get; }
    string    CacheKey           { get; }
    TimeSpan? SlidingExpiration  { get; }
}
```

### 4.5 `IValidateMe`

Marker interface — applied to commands/queries that must pass through `ValidationPipelineBehavior`:

```csharp
public interface IValidateMe { }
```

> **Rule:** Always add `, IValidateMe` to any command or paged query record/class
> that has a corresponding `AbstractValidator<T>`.

### 4.6 `IDateTimeService`

```csharp
public interface IDateTimeService
{
    DateTime NowUtc { get; }
}
```

> **Rule:** Never use `DateTime.UtcNow` directly in handlers.
> Always inject `IDateTimeService` and use `dateTimeService.NowUtc`.

### 4.7 Other Interfaces

| Interface             | Purpose                                                                            |
| --------------------- | ---------------------------------------------------------------------------------- |
| `IEmailService`       | `Task<string> SendAsync(SendEmailDto request)`                                     |
| `IFileStorageService` | `SaveFileAsync(IFormFile, folderName)` / `DeleteFile(fileName, folderName)`        |
| `ISessionWrapper`     | `GetFromSession<T>` / `SetInSession<T>` / `RemoveFromSession`                      |
| `IApiRequest`         | Generic HTTP client abstraction (GetAsync / PostAsync / UpdateAsync / DeleteAsync) |

---

## 5. ResponseWrapper

All handlers return either `IResponseWrapper` (no data) or `IResponseWrapper<T>` (with data).

### 5.1 Factory Methods

```csharp
// No-data responses (commands, deletes)
ResponseWrapper.Success();
ResponseWrapper.Success("message");
ResponseWrapper.Fail("error message");
ResponseWrapper.Fail(listOfMessages);

// Data-carrying responses (queries)
ResponseWrapper<T>.Success(data);
ResponseWrapper<T>.Success(data, "message");
ResponseWrapper<T>.Fail("error message");
ResponseWrapper<T>.Fail(listOfMessages);
```

### 5.2 Return-Type Decision Table

| Scenario                           | Return type                                 |
| ---------------------------------- | ------------------------------------------- |
| Create / Delete (no data returned) | `IResponseWrapper`                          |
| Create returning a new Id          | `IResponseWrapper<int>`                     |
| Single-entity query                | `IResponseWrapper<MyResponse>`              |
| List query                         | `IResponseWrapper<List<MyResponse>>`        |
| Paged query                        | `IResponseWrapper<PagedResult<MyResponse>>` |

---

## 6. Pagination

### 6.1 `PagedFilterRequest`

Standard input for any paged query:

```csharp
public class PagedFilterRequest
{
    public int     PageNumber    { get; set; } = 1;       // 1-based, default = 1
    public int     PageSize      { get; set; } = 10;      // max = 100
    public string? SearchTerm    { get; set; }
    public string? SortBy        { get; set; } = "";
    public string? SortDirection { get; set; } = "asc";   // "asc" | "desc"
    public bool?   IsActive      { get; set; }
}
```

### 6.2 `PagedResult<T>`

```csharp
// Factory method — always use this
PagedResult<T>.Create(items, totalCount, pageNumber, pageSize);
```

Computed properties: `TotalPages`, `HasPreviousPage`, `HasNextPage`.

### 6.3 `PagedFilterValidator`

Built-in validator for `PagedFilterRequest`. Already registered — no extra setup needed.

Rules:

- `PageNumber > 0`
- `0 < PageSize ≤ 100`
- `SortDirection` must be `"asc"` or `"desc"`

---

## 7. Pipeline Behavior

`ValidationPipelineBehavior<TRequest, TResponse>` runs automatically for every
`IRequest<TResponse>` that also implements `IValidateMe`.

Flow:

1. Resolve all `IValidator<TRequest>` instances from DI
2. Run validators in parallel (`Task.WhenAll`)
3. Collect failures
4. If failures present → return `ResponseWrapper.Fail(errorMessages)` without calling the handler
5. If no failures → delegate to the next handler in the pipeline

> **Rule:** `TResponse` **must** be `IResponseWrapper` or `IResponseWrapper<T>`.
> The behavior reflectively calls the correct static `Fail(List<string>)` overload.

---

## 8. Feature Folder Structure

Every feature follows a **vertical slice** layout inside `Features/<FeatureName>/`:

```
Features/
└── MyFeature/
    ├── MyFeatureCacheKeys.cs          ← static cache-key registry
    ├── MyFeatureMappingConfig.cs      ← Mapster IRegister (if needed)
    ├── Commands/
    │   ├── Create/
    │   │   ├── CreateMyFeatureCommand.cs
    │   │   └── CreateMyFeatureCommandValidator.cs
    │   ├── Update/
    │   │   ├── UpdateMyFeatureCommand.cs
    │   │   └── UpdateMyFeatureCommandValidator.cs
    │   ├── Delete/
    │   │   ├── DeleteMyFeatureCommand.cs
    │   │   └── DeleteMyFeatureCommandValidator.cs  (only if validation needed)
    │   └── MyFeatureWriteGuards.cs    ← internal static guard helpers (complex features)
    ├── Events/
    │   └── MyFeatureCreatedEvent.cs   ← INotification + INotificationHandler (co-located)
    └── Queries/
        ├── MyFeatureResponse.cs       ← shared response record (in the Queries/ folder root)
        ├── GetAllMyFeature/
        │   └── GetAllMyFeatureQuery.cs
        ├── GetMyFeatureById/
        │   └── GetMyFeatureByIdQuery.cs
        └── GetMyFeaturePaged/
            ├── GetMyFeaturePagedQuery.cs
            └── GetMyFeaturePagedQueryValidator.cs
```

---

## 9. Command Pattern

### 9.1 Simple Command (no data back)

```csharp
// Record declaration — one line, implements IRequest<IResponseWrapper>, IValidateMe
public record CreateMyFeatureCommand(
    string Name,
    bool   IsActive
) : IRequest<IResponseWrapper>, IValidateMe;

// Handler — primary-constructor injection
public class CreateMyFeatureCommandHandler(
    IApplicationDbContext context,
    ICacheService cacheService)
    : IRequestHandler<CreateMyFeatureCommand, IResponseWrapper>
{
    public async ValueTask<IResponseWrapper> Handle(
        CreateMyFeatureCommand request, CancellationToken ct)
    {
        var entity = request.Adapt<MyFeature>();

        await context.MyFeatures.AddAsync(entity, ct);
        await context.SaveChangesAsync(ct);

        // Invalidate all related cache keys
        foreach (var key in MyFeatureCacheKeys.All)
            cacheService.Remove(key);

        return ResponseWrapper.Success("MyFeature created successfully.");
    }
}
```

### 9.2 Command Returning a Typed Value (e.g., new Id)

```csharp
public record CreateMyFeatureCommand(...) : IRequest<IResponseWrapper<int>>, IValidateMe;

// Handler returns
return ResponseWrapper<int>.Success(entity.Id, "Created successfully.");
```

### 9.3 Command with Transaction + Outbox

Use explicit transactions when publishing domain events via the outbox:

```csharp
await context.StartTransaction(ct);
// ...
await context.Categories.AddAsync(category, ct);
await context.SaveChangesAsync(ct);
context.AddOutboxMessage(new MyFeatureCreatedEvent(entity.Id));
await context.SaveChangesAsync(ct);
await context.CommitTransaction(ct);
```

Always wrap in try/catch and call `RollbackTransaction` on failure.

### 9.4 Update Command Pattern

```csharp
// 1. Look up existing entity
var entity = await context.MyFeatures.FindAsync(new object[] { request.Id }, ct);
if (entity == null) return ResponseWrapper.Fail("Not found.");

// 2. Apply changes via Mapster
request.Adapt(entity);

// 3. Persist
context.MyFeatures.Update(entity);
await context.SaveChangesAsync(ct);

// 4. Bust cache
foreach (var key in MyFeatureCacheKeys.All)
    cacheService.Remove(key);

return ResponseWrapper.Success("Updated successfully.");
```

### 9.5 Delete Command Pattern

```csharp
var entity = await context.MyFeatures
    .FirstOrDefaultAsync(x => x.Id == request.Id, ct);
if (entity == null) return ResponseWrapper.Fail("Not found.");

context.MyFeatures.Remove(entity);
await context.SaveChangesAsync(ct);

foreach (var key in MyFeatureCacheKeys.All)
    cacheService.Remove(key);

return ResponseWrapper.Success("Deleted successfully.");
```

---

## 10. Query Pattern

### 10.1 Get-By-Id Query (with cache + date-window validation)

```csharp
public record GetMyFeatureByIdQuery(int Id) : IRequest<IResponseWrapper<MyFeatureResponse>>;

public class GetMyFeatureByIdQueryHandler(
    IApplicationDbContext context,
    ICacheService cacheService,
    IDateTimeService dateTimeService)
    : IRequestHandler<GetMyFeatureByIdQuery, IResponseWrapper<MyFeatureResponse>>
{
    public async ValueTask<IResponseWrapper<MyFeatureResponse>> Handle(
        GetMyFeatureByIdQuery request, CancellationToken ct)
    {
        var cacheKey = MyFeatureCacheKeys.GetById(request.Id);
        if (cacheService.TryGet<MyFeatureResponse>(cacheKey, out var cached))
            return ResponseWrapper<MyFeatureResponse>.Success(cached);

        var entity = await context.MyFeatures
            .AsNoTracking()
            .Where(x => x.IsActive)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity == null)
            return ResponseWrapper<MyFeatureResponse>.Fail("Not found.");

        var response = entity.Adapt<MyFeatureResponse>();
        cacheService.Set(cacheKey, response);

        return ResponseWrapper<MyFeatureResponse>.Success(response);
    }
}
```

### 10.2 Get-All Query (with time-bucketed caching)

For queries involving time-sensitive visibility windows (e.g., `StartDate`/`EndDate`),
bucket the cache key by a time granularity to prevent stale data:

```csharp
var now        = dateTimeService.NowUtc;
var timeBucket = now.Ticks / TimeSpan.FromMinutes(5).Ticks; // 5-min bucket
var cacheKey   = $"{MyFeatureCacheKeys.GetAll}_{timeBucket}";
```

Use `ProjectToType<MyFeatureResponse>()` (Mapster EF projection) for list queries:

```csharp
var items = await context.MyFeatures
    .AsNoTracking()
    .Where(x => x.IsActive)
    .OrderBy(x => x.SortOrder).ThenBy(x => x.Id)
    .ProjectToType<MyFeatureResponse>()
    .ToListAsync(ct);
```

### 10.3 Paged Query

```csharp
public class GetMyFeaturePagedQuery
    : IRequest<IResponseWrapper<PagedResult<MyFeatureResponse>>>, IValidateMe
{
    public PagedFilterRequest PagedFilterRequest { get; set; } = new();
}
```

Standard handler skeleton:

```csharp
var pf         = request.PagedFilterRequest;
var now        = dateTimeService.NowUtc;
var timeBucket = now.Ticks / TimeSpan.FromMinutes(1).Ticks;
var cacheKey   = MyFeatureCacheKeys.GetPaged($"{pf}_{timeBucket}");

if (cacheService.TryGet<PagedResult<MyFeatureResponse>>(cacheKey, out var cached))
    return ResponseWrapper<PagedResult<MyFeatureResponse>>.Success(cached);

var query = context.MyFeatures.AsNoTracking().Where(x => x.IsActive);

// 1. Filtering
if (!string.IsNullOrWhiteSpace(pf.SearchTerm))
{
    var term = pf.SearchTerm.Trim().ToLower();
    query = query.Where(x => x.Name.ToLower().Contains(term));
}

// 2. Sorting (switch expression)
query = pf.SortBy?.ToLower() switch
{
    "name" => pf.SortDirection == "desc"
        ? query.OrderByDescending(x => x.Name)
        : query.OrderBy(x => x.Name),
    _ => query.OrderBy(x => x.Id)
};

// 3. Count + page
var totalCount = await query.CountAsync(ct);
var items = await query
    .Skip((pf.PageNumber - 1) * pf.PageSize)
    .Take(pf.PageSize)
    .ProjectToType<MyFeatureResponse>()
    .ToListAsync(ct);

var result = PagedResult<MyFeatureResponse>.Create(items, totalCount, pf.PageNumber, pf.PageSize);
cacheService.Set(cacheKey, result);
return ResponseWrapper<PagedResult<MyFeatureResponse>>.Success(result);
```

---

## 11. Validators

```csharp
public class CreateMyFeatureCommandValidator : AbstractValidator<CreateMyFeatureCommand>
{
    public CreateMyFeatureCommandValidator()
    {
        RuleFor(v => v.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(v => v.SortOrder)
            .GreaterThanOrEqualTo(0);
    }
}
```

Rules:

- Class name = `<CommandOrQueryName>Validator`
- Always `AbstractValidator<T>` — no base class or interface needed beyond that
- All rules go in the constructor body
- Match `[StringLength(n)]` constraints from the Domain entity in `MaximumLength(n)` rules
- For paged queries, a validator is required when the query implements `IValidateMe`

---

## 12. Response Records

Response records live at `Features/<FeatureName>/Queries/<FeatureName>Response.cs`:

```csharp
// Positional record — covers all public-facing properties
public record MyFeatureResponse(
    int    Id,
    string Name,
    bool   IsActive,
    int    SortOrder
    // include RowVersion only when optimistic concurrency is needed in the UI
);
```

> **Rules:**
>
> - Use C# `record` (not class/struct) for all response DTOs
> - Include only properties needed by the API consumer — not audit fields
> - Place in the `Queries/` folder of the feature, **not** in the command folder

---

## 13. Mapping Configuration (Mapster)

### 13.1 Simple (auto-mapping)

```csharp
public class MyFeatureMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<MyFeature, MyFeatureResponse>();   // auto-maps matching names
    }
}
```

### 13.2 Custom (explicit construction)

```csharp
config.NewConfig<MyFeature, MyFeatureResponse>()
    .ConstructUsing(src => new MyFeatureResponse(
        src.Id,
        src.Name,
        src.IsActive,
        src.SortOrder
    ));
```

### 13.3 Adapt Usage in Handlers

```csharp
// Command → Entity (create)
var entity = request.Adapt<MyFeature>();

// Command → Entity (update, in-place)
request.Adapt(entity);

// Entity → Response
var response = entity.Adapt<MyFeatureResponse>();

// IQueryable projection (list queries — preferred)
.ProjectToType<MyFeatureResponse>()
```

---

## 14. Cache Key Registry

Every feature with caching must have a **static** `FeatureCacheKeys` class:

```csharp
namespace BookLand.Application.Features.MyFeature
{
    public static class MyFeatureCacheKeys
    {
        // Static keys (no parameters)
        public static string GetAll      => "myfeatures:all";
        public static string GetAllAdmin => "myfeatures:admin:all";

        // Dynamic keys (with parameters)
        public static string GetById(int id)        => $"myfeatures:get-by-id:{id}";
        public static string GetByIdAdmin(int id)   => $"myfeatures:admin:get-by-id:{id}";
        public static string GetPaged(string filter) => $"myfeatures:paged:{filter}";

        // Invalidation set — used in command handlers
        public static IEnumerable<string> All => new List<string>
        {
            GetAll,
            GetAllAdmin,
            "myfeatures:get-by-id",   // prefix — Remove() uses prefix matching in the infra layer
            "myfeatures:paged",
        };
    }
}
```

> **Cache invalidation rule:** After every successful Create / Update / Delete,
> iterate `MyFeatureCacheKeys.All` and call `cacheService.Remove(key)` for each.

---

## 15. Domain Events (INotification)

Used for cross-cutting side-effects (logging, audit, outbox dispatch).
Event + handler are **co-located** in the same file inside `Events/`:

```csharp
public class MyFeatureCreatedEvent : INotification
{
    public MyFeatureCreatedEvent(int id) => MyFeatureId = id;
    public int MyFeatureId { get; }
}

public class MyFeatureCreatedEventHandler(ILogger<MyFeatureCreatedEventHandler> logger)
    : INotificationHandler<MyFeatureCreatedEvent>
{
    public async ValueTask Handle(MyFeatureCreatedEvent notification, CancellationToken ct)
    {
        logger.LogInformation("MyFeatureCreatedEvent for Id {Id}", notification.MyFeatureId);
        await Task.CompletedTask;
    }
}
```

Events are written to the `OutboxMessages` table via `context.AddOutboxMessage(new MyFeatureCreatedEvent(id))`,
inside the same transaction as the entity save.

---

## 16. Guard Helpers (WriteGuards)

For complex write-side validations that require database access, use an
**internal static** guard class at `Commands/<FeatureName>WriteGuards.cs`:

```csharp
internal static class MyFeatureWriteGuards
{
    public static string NormalizeKey(string value) => value.Trim().ToUpperInvariant();

    public static async Task<string?> ValidateSomeBusinessRuleAsync(
        IApplicationDbContext db, int id, CancellationToken ct)
    {
        // Return null = valid; return a string = error message
    }

    public static bool IsUniqueConstraintViolation(DbUpdateException ex)
        => (ex.InnerException?.Message ?? ex.Message)
            .Contains("duplicate key", StringComparison.OrdinalIgnoreCase);

    public static string GetUniqueConstraintMessage(DbUpdateException ex) => "...";
}
```

---

## 17. Application Enums (`Enums/AppEnums.cs`)

Nested inside the `AppEnums` class:

| Enum                 | Values                                        |
| -------------------- | --------------------------------------------- |
| `OperationStatus`    | `Ok=1`, `Error=2`, `ValidationError=3`        |
| `MsgType`            | `Success=1`, `Error=2`, `Warning=3`, `Info=4` |
| `DataOrderDirection` | `Asc`, `Desc`                                 |
| `AuditType`          | `None=0`, `Create=1`, `Update=2`, `Delete=3`  |

---

## 18. Shared Constants (`Dtos/Common/SD.cs`)

```csharp
public class SD
{
    public static string ErrorOccured = "An error occured. Please try again later.";
}
```

Use `SD.ErrorOccured` as the fallback generic error message in catch blocks.

---

## 19. Adding a New Feature — Step-by-Step

1. **Create the feature folder**: `Features/<FeatureName>/`
2. **Cache keys**: Add `<FeatureName>CacheKeys.cs` — define GetAll, GetById, GetPaged keys + `All` collection
3. **Response record**: `Queries/<FeatureName>Response.cs`
4. **Mapping config**: `<FeatureName>MappingConfig.cs` implementing `IRegister`
5. **Commands**:
   - `Commands/Create/<FeatureName>Command.cs` — record + handler (implement `IRequest<IResponseWrapper>`, `IValidateMe`)
   - `Commands/Create/<FeatureName>CommandValidator.cs`
   - Repeat for Update / Delete
6. **Queries**:
   - `Queries/GetAll<FeatureName>/GetAll<FeatureName>Query.cs` — with cache
   - `Queries/Get<FeatureName>ById/Get<FeatureName>ByIdQuery.cs` — with cache
   - `Queries/Get<FeatureName>Paged/Get<FeatureName>PagedQuery.cs` + validator
7. **Events** (optional): `Events/<FeatureName>CreatedEvent.cs` + handler
8. **`IApplicationDbContext`**: Add `DbSet<MyFeature> MyFeatures { get; }` to the interface
9. **Domain**: Ensure the entity exists in `BookLand.Domain/Entities/`

---

## 20. Namespace Conventions

| Folder                                    | Namespace                                                     |
| ----------------------------------------- | ------------------------------------------------------------- |
| `Features/Banners/Commands/Create/`       | `BookLand.Application.Features.Banners.Commands.Create`       |
| `Features/Banners/Queries/GetBannerById/` | `BookLand.Application.Features.Banners.Queries.GetBannerById` |
| `Features/Banners/Queries/` (response)    | `BookLand.Application.Features.Banners.Queries`               |
| `Features/Banners/Events/`                | `BookLand.Application.Features.Banners.Events`                |
| `Interfaces/Common/`                      | `BookLand.Application.Interfaces.Common`                      |
| `Dtos/Pagination/`                        | `BookLand.Application.Dtos.Pagination`                        |
| `Dtos/Wrappers/`                          | `BookLand.Application.Dtos.Wrappers`                          |
| `Enums/`                                  | `BookLand.Application.Enums`                                  |

---

## 21. Admin vs Public Query Convention

Complex features expose **two variants** of each query:

- **Public** (storefront): filters `IsActive = true`, applies date-window filters
- **Admin**: returns all records regardless of status/date, uses separate cache keys (`admin:` prefix)

Naming:

- `GetAllBannersQuery` / `GetAllBannersAdminQuery`
- `GetBannerByIdQuery` / `GetBannerByIdAdminQuery`
- `GetBannersPagedQuery` / `GetBannersPagedAdminQuery`
