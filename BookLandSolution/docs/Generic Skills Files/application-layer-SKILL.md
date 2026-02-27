---
name: aspnetcore-application-layer
description: >
  Reference guide covering the design patterns, conventions, interfaces, DTOs,
  pipeline behaviors, caching strategy, mapping configuration, and feature folder
  structure for the Application layer of any ASP.NET Core (.NET 10+) Clean Architecture
  project using CQRS + Mediator + FluentValidation + Mapster.
  Use this skill whenever creating, modifying, or reviewing commands, queries, validators,
  response models, or any application-layer service contract. Trigger this skill for any
  request involving the words "command", "query", "handler", "CQRS", "mediator", "feature
  folder", "application layer", "ResponseWrapper", "paged query", "cache keys", "pipeline
  behavior", "IValidateMe", or "IApplicationDbContext" — even if the user doesn't explicitly
  ask for a skill. Always use this skill before writing any application-layer class so
  conventions are applied from the very first line of code.
---

# ASP.NET Core — Application Layer Skill

## 1. Project Overview

`{Project}.Application` is the **CQRS + mediator** orchestration layer targeting **.NET 10+**.
It sits between the Domain and Infrastructure layers, depending on:

- `{Project}.Domain` — entities and domain contracts
- **Mediator** (source-generator variant) — CQRS dispatching
- **FluentValidation** — command/query validation
- **Mapster** — object-to-object mapping
- **Microsoft.EntityFrameworkCore** — `DbSet<>` / `AsNoTracking` / LINQ extensions
- **Microsoft.AspNetCore.Http** — `IFormFile`, `StatusCodes`

Substitute `{Project}` with your actual solution name throughout (e.g., `MyApp`).

```
{Project}.Application/
├── {Project}.Application.csproj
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
│   └── (one folder per domain feature — see §8)
└── Interfaces/
    └── Common/        (see §4)
```

---

## 2. Global Usings

Declared **once** in `GlobalUsings.cs`. Never repeat in individual files:

```csharp
global using FluentValidation;
global using Mediator;
global using {Project}.Application.Interfaces.Common;
global using System.Security.Claims;
global using {Project}.Application.Dtos.Wrappers;
global using {Project}.Application.Dtos.Email;
global using {Project}.Domain.Entities;
global using Mapster;
global using Microsoft.EntityFrameworkCore;
global using System.Collections.Generic;
```

> **Rule:** Add an explicit `using` only for namespaces NOT in the global list.
> Common additions: `{Project}.Domain.Enums`, `{Project}.Application.Dtos.Pagination`,
> `Microsoft.AspNetCore.Http`, `Microsoft.Extensions.Logging`.

---

## 3. Service Registration

`ServiceCollectionExtensions.AddApplicationServices()` (called from the host) registers:

| Service                        | How                                                                                   |
| ------------------------------ | ------------------------------------------------------------------------------------- |
| **FluentValidation**           | `AddValidatorsFromAssembly` — scans all `AbstractValidator<T>` in the assembly        |
| **Mediator**                   | `AddMediator` scoped, namespace `{Project}.Application`                               |
| **ValidationPipelineBehavior** | `AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehavior<,>))`   |
| **Mapster**                    | `AddMapster()` — discovers all `IRegister` classes automatically                      |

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

    // Add one DbSet<T> per domain entity:
    DbSet<MyEntity>      MyEntities      { get; }
    DbSet<AuditTrail>    AuditTrails     { get; }
    DbSet<OutboxMessage> OutboxMessages  { get; }

    void AddOutboxMessage<TNotification>(TNotification notification) where TNotification : class;
}
```

> **Rule:** When a new entity is added to the domain, add a corresponding
> `DbSet<NewEntity>` property here.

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

Marker interface for queries that support cacheable behavior:

```csharp
public interface ICacheAbleMediatorQuery
{
    bool      BypassCache       { get; }
    string    CacheKey          { get; }
    TimeSpan? SlidingExpiration { get; }
}
```

### 4.5 `IValidateMe`

Marker interface — applied to commands/queries that must pass through `ValidationPipelineBehavior`:

```csharp
public interface IValidateMe { }
```

> **Rule:** Always add `, IValidateMe` to any command or paged query that has a
> corresponding `AbstractValidator<T>`.

### 4.6 `IDateTimeService`

```csharp
public interface IDateTimeService
{
    DateTime NowUtc { get; }
}
```

> **Rule:** Never use `DateTime.UtcNow` directly in handlers.
> Always inject `IDateTimeService` and use `_dateTimeService.NowUtc`.

### 4.7 Other Interfaces

| Interface             | Purpose                                                                              |
| --------------------- | ------------------------------------------------------------------------------------ |
| `IEmailService`       | `Task<string> SendAsync(SendEmailDto request)`                                       |
| `IFileStorageService` | `SaveFileAsync(IFormFile, folderName)` / `DeleteFile(fileName, folderName)`          |
| `ISessionWrapper`     | `GetFromSession<T>` / `SetInSession<T>` / `RemoveFromSession`                        |
| `IApiRequest`         | Generic HTTP client abstraction (GetAsync / PostAsync / UpdateAsync / DeleteAsync)   |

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

| Scenario                           | Return type                                  |
| ---------------------------------- | -------------------------------------------- |
| Create / Delete (no data returned) | `IResponseWrapper`                           |
| Create returning a new Id          | `IResponseWrapper<int>`                      |
| Single-entity query                | `IResponseWrapper<MyResponse>`               |
| List query                         | `IResponseWrapper<List<MyResponse>>`         |
| Paged query                        | `IResponseWrapper<PagedResult<MyResponse>>`  |

---

## 6. Pagination

### 6.1 `PagedFilterRequest`

Standard input for any paged query:

```csharp
public class PagedFilterRequest
{
    public int     PageNumber    { get; set; } = 1;      // 1-based
    public int     PageSize      { get; set; } = 10;     // max = 100
    public string? SearchTerm    { get; set; }
    public string? SortBy        { get; set; } = "";
    public string? SortDirection { get; set; } = "asc";  // "asc" | "desc"
    public bool?   IsActive      { get; set; }
}
```

### 6.2 `PagedResult<T>`

```csharp
// Always use the factory method
PagedResult<T>.Create(items, totalCount, pageNumber, pageSize);
```

Computed properties: `TotalPages`, `HasPreviousPage`, `HasNextPage`.

### 6.3 `PagedFilterValidator`

Built-in validator — already registered, no extra setup needed.
Rules: `PageNumber > 0`, `0 < PageSize ≤ 100`, `SortDirection` ∈ `{"asc", "desc"}`.

---

## 7. Pipeline Behavior

`ValidationPipelineBehavior<TRequest, TResponse>` runs automatically for every
`IRequest<TResponse>` that also implements `IValidateMe`.

Flow:

1. Resolve all `IValidator<TRequest>` instances from DI
2. Run validators in parallel (`Task.WhenAll`)
3. Collect failures
4. Failures present → return `ResponseWrapper.Fail(errorMessages)` without calling the handler
5. No failures → delegate to the next handler

> **Rule:** `TResponse` **must** be `IResponseWrapper` or `IResponseWrapper<T>`.
> The behavior reflectively calls the correct static `Fail(List<string>)` overload.

---

## 8. Feature Folder Structure

Every feature follows a **vertical slice** layout inside `Features/{FeatureName}/`:

```
Features/
└── {FeatureName}/
    ├── {FeatureName}CacheKeys.cs           ← static cache-key registry
    ├── {FeatureName}MappingConfig.cs       ← Mapster IRegister (if needed)
    ├── Commands/
    │   ├── Create/
    │   │   ├── Create{FeatureName}Command.cs
    │   │   └── Create{FeatureName}CommandValidator.cs
    │   ├── Update/
    │   │   ├── Update{FeatureName}Command.cs
    │   │   └── Update{FeatureName}CommandValidator.cs
    │   ├── Delete/
    │   │   ├── Delete{FeatureName}Command.cs
    │   │   └── Delete{FeatureName}CommandValidator.cs  (only if validation needed)
    │   └── {FeatureName}WriteGuards.cs     ← internal static guard helpers (complex features)
    ├── Events/
    │   └── {FeatureName}CreatedEvent.cs    ← INotification + INotificationHandler co-located
    └── Queries/
        ├── {FeatureName}Response.cs        ← shared response record
        ├── GetAll{FeatureName}/
        │   └── GetAll{FeatureName}Query.cs
        ├── Get{FeatureName}ById/
        │   └── Get{FeatureName}ByIdQuery.cs
        └── Get{FeatureName}Paged/
            ├── Get{FeatureName}PagedQuery.cs
            └── Get{FeatureName}PagedQueryValidator.cs
```

---

## 9. Command Patterns

### 9.1 Simple Command (no data back)

```csharp
public record Create{FeatureName}Command(
    string Name,
    bool   IsActive
) : IRequest<IResponseWrapper>, IValidateMe;

public class Create{FeatureName}CommandHandler(
    IApplicationDbContext context,
    ICacheService cacheService)
    : IRequestHandler<Create{FeatureName}Command, IResponseWrapper>
{
    public async ValueTask<IResponseWrapper> Handle(
        Create{FeatureName}Command request, CancellationToken ct)
    {
        var entity = request.Adapt<{FeatureName}>();

        await context.{FeatureName}s.AddAsync(entity, ct);
        await context.SaveChangesAsync(ct);

        foreach (var key in {FeatureName}CacheKeys.All)
            cacheService.Remove(key);

        return ResponseWrapper.Success("{FeatureName} created successfully.");
    }
}
```

### 9.2 Command Returning a Typed Value (e.g., new Id)

```csharp
public record Create{FeatureName}Command(...) : IRequest<IResponseWrapper<int>>, IValidateMe;

// Handler returns:
return ResponseWrapper<int>.Success(entity.Id, "Created successfully.");
```

### 9.3 Command with Transaction + Outbox

```csharp
await context.StartTransaction(ct);
try
{
    await context.{FeatureName}s.AddAsync(entity, ct);
    await context.SaveChangesAsync(ct);
    context.AddOutboxMessage(new {FeatureName}CreatedEvent(entity.Id));
    await context.SaveChangesAsync(ct);
    await context.CommitTransaction(ct);
}
catch
{
    await context.RollbackTransaction(ct);
    throw;
}
```

### 9.4 Update Command Pattern

```csharp
var entity = await context.{FeatureName}s.FindAsync(new object[] { request.Id }, ct);
if (entity == null) return ResponseWrapper.Fail("Not found.");

request.Adapt(entity);   // in-place Mapster mapping

context.{FeatureName}s.Update(entity);
await context.SaveChangesAsync(ct);

foreach (var key in {FeatureName}CacheKeys.All)
    cacheService.Remove(key);

return ResponseWrapper.Success("Updated successfully.");
```

### 9.5 Delete Command Pattern

```csharp
var entity = await context.{FeatureName}s
    .FirstOrDefaultAsync(x => x.Id == request.Id, ct);
if (entity == null) return ResponseWrapper.Fail("Not found.");

context.{FeatureName}s.Remove(entity);
await context.SaveChangesAsync(ct);

foreach (var key in {FeatureName}CacheKeys.All)
    cacheService.Remove(key);

return ResponseWrapper.Success("Deleted successfully.");
```

---

## 10. Query Patterns

### 10.1 Get-By-Id (with cache)

```csharp
public record Get{FeatureName}ByIdQuery(int Id)
    : IRequest<IResponseWrapper<{FeatureName}Response>>;

public class Get{FeatureName}ByIdQueryHandler(
    IApplicationDbContext context,
    ICacheService cacheService)
    : IRequestHandler<Get{FeatureName}ByIdQuery, IResponseWrapper<{FeatureName}Response>>
{
    public async ValueTask<IResponseWrapper<{FeatureName}Response>> Handle(
        Get{FeatureName}ByIdQuery request, CancellationToken ct)
    {
        var cacheKey = {FeatureName}CacheKeys.GetById(request.Id);
        if (cacheService.TryGet<{FeatureName}Response>(cacheKey, out var cached))
            return ResponseWrapper<{FeatureName}Response>.Success(cached);

        var entity = await context.{FeatureName}s
            .AsNoTracking()
            .Where(x => x.IsActive)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity == null)
            return ResponseWrapper<{FeatureName}Response>.Fail("Not found.");

        var response = entity.Adapt<{FeatureName}Response>();
        cacheService.Set(cacheKey, response);

        return ResponseWrapper<{FeatureName}Response>.Success(response);
    }
}
```

### 10.2 Get-All (with time-bucketed cache)

For time-sensitive visibility windows (e.g., `StartDate`/`EndDate`), bucket the cache key:

```csharp
var now        = dateTimeService.NowUtc;
var timeBucket = now.Ticks / TimeSpan.FromMinutes(5).Ticks; // 5-min bucket
var cacheKey   = $"{FeatureName}CacheKeys.GetAll_{timeBucket}";
```

Use `ProjectToType<>` (Mapster EF projection) for list queries:

```csharp
var items = await context.{FeatureName}s
    .AsNoTracking()
    .Where(x => x.IsActive)
    .OrderBy(x => x.SortOrder).ThenBy(x => x.Id)
    .ProjectToType<{FeatureName}Response>()
    .ToListAsync(ct);
```

### 10.3 Paged Query

```csharp
public class Get{FeatureName}PagedQuery
    : IRequest<IResponseWrapper<PagedResult<{FeatureName}Response>>>, IValidateMe
{
    public PagedFilterRequest PagedFilterRequest { get; set; } = new();
}
```

Handler skeleton:

```csharp
var pf         = request.PagedFilterRequest;
var now        = dateTimeService.NowUtc;
var timeBucket = now.Ticks / TimeSpan.FromMinutes(1).Ticks;
var cacheKey   = {FeatureName}CacheKeys.GetPaged($"{pf}_{timeBucket}");

if (cacheService.TryGet<PagedResult<{FeatureName}Response>>(cacheKey, out var cached))
    return ResponseWrapper<PagedResult<{FeatureName}Response>>.Success(cached);

var query = context.{FeatureName}s.AsNoTracking().Where(x => x.IsActive);

// 1. Filter
if (!string.IsNullOrWhiteSpace(pf.SearchTerm))
{
    var term = pf.SearchTerm.Trim().ToLower();
    query = query.Where(x => x.Name.ToLower().Contains(term));
}

// 2. Sort (add cases matching your entity's sortable fields)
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
    .ProjectToType<{FeatureName}Response>()
    .ToListAsync(ct);

var result = PagedResult<{FeatureName}Response>.Create(items, totalCount, pf.PageNumber, pf.PageSize);
cacheService.Set(cacheKey, result);
return ResponseWrapper<PagedResult<{FeatureName}Response>>.Success(result);
```

---

## 11. Validators

```csharp
public class Create{FeatureName}CommandValidator
    : AbstractValidator<Create{FeatureName}Command>
{
    public Create{FeatureName}CommandValidator()
    {
        RuleFor(v => v.Name)
            .NotEmpty()
            .MaximumLength(100);   // match [StringLength(n)] from the domain entity

        RuleFor(v => v.SortOrder)
            .GreaterThanOrEqualTo(0);
    }
}
```

Rules:
- Class name = `{CommandOrQueryName}Validator`
- Always `AbstractValidator<T>` — no extra base class or interface needed
- All rules go in the constructor body
- `MaximumLength(n)` must match `[StringLength(n)]` on the domain entity
- Paged queries need a validator when the query implements `IValidateMe`

---

## 12. Response Records

```csharp
// File: Features/{FeatureName}/Queries/{FeatureName}Response.cs
public record {FeatureName}Response(
    int    Id,
    string Name,
    bool   IsActive,
    int    SortOrder
    // include RowVersion only when optimistic concurrency is needed in the UI
);
```

> **Rules:**
> - Use C# `record` (not class/struct) for all response DTOs
> - Include only properties needed by the API consumer — omit audit/infrastructure fields
> - Place in the feature's `Queries/` folder, **not** in the Commands folder

---

## 13. Mapping Configuration (Mapster)

### Auto-mapping (matching property names)

```csharp
public class {FeatureName}MappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<{FeatureName}, {FeatureName}Response>();
    }
}
```

### Custom construction (explicit)

```csharp
config.NewConfig<{FeatureName}, {FeatureName}Response>()
    .ConstructUsing(src => new {FeatureName}Response(
        src.Id,
        src.Name,
        src.IsActive,
        src.SortOrder
    ));
```

### Adapt usage in handlers

```csharp
var entity   = request.Adapt<{FeatureName}>();          // Command → new Entity
request.Adapt(entity);                                   // Command → update in-place
var response = entity.Adapt<{FeatureName}Response>();   // Entity → Response
// IQueryable projection (preferred for lists):
.ProjectToType<{FeatureName}Response>()
```

---

## 14. Cache Key Registry

Every feature with caching needs a **static** `{FeatureName}CacheKeys` class:

```csharp
namespace {Project}.Application.Features.{FeatureName}
{
    public static class {FeatureName}CacheKeys
    {
        // Static keys
        public static string GetAll      => "{featurename}:all";
        public static string GetAllAdmin => "{featurename}:admin:all";

        // Dynamic keys
        public static string GetById(int id)         => $"{{featurename}}:get-by-id:{id}";
        public static string GetByIdAdmin(int id)    => $"{{featurename}}:admin:get-by-id:{id}";
        public static string GetPaged(string filter) => $"{{featurename}}:paged:{filter}";

        // Invalidation set — used in command handlers
        public static IEnumerable<string> All => new List<string>
        {
            GetAll,
            GetAllAdmin,
            "{featurename}:get-by-id",  // prefix — infra Remove() uses prefix matching
            "{featurename}:paged",
        };
    }
}
```

> **Cache invalidation rule:** After every successful Create / Update / Delete,
> iterate `{FeatureName}CacheKeys.All` and call `cacheService.Remove(key)` for each.

---

## 15. Domain Events (INotification)

Event + handler are **co-located** in the same file inside `Events/`:

```csharp
public class {FeatureName}CreatedEvent : INotification
{
    public {FeatureName}CreatedEvent(int id) => {FeatureName}Id = id;
    public int {FeatureName}Id { get; }
}

public class {FeatureName}CreatedEventHandler(
    ILogger<{FeatureName}CreatedEventHandler> logger)
    : INotificationHandler<{FeatureName}CreatedEvent>
{
    public async ValueTask Handle(
        {FeatureName}CreatedEvent notification, CancellationToken ct)
    {
        logger.LogInformation("{FeatureName}CreatedEvent for Id {Id}",
            notification.{FeatureName}Id);
        await Task.CompletedTask;
    }
}
```

Write to the outbox inside the same transaction as the entity save:
```csharp
context.AddOutboxMessage(new {FeatureName}CreatedEvent(entity.Id));
```

---

## 16. Guard Helpers (WriteGuards)

For complex write-side validations that require database access:

```csharp
// File: Commands/{FeatureName}WriteGuards.cs
internal static class {FeatureName}WriteGuards
{
    public static string NormalizeKey(string value) =>
        value.Trim().ToUpperInvariant();

    // Returns null = valid; returns a string = error message
    public static async Task<string?> ValidateSomeBusinessRuleAsync(
        IApplicationDbContext db, int id, CancellationToken ct)
    {
        // ...
        return null;
    }

    public static bool IsUniqueConstraintViolation(DbUpdateException ex)
        => (ex.InnerException?.Message ?? ex.Message)
            .Contains("duplicate key", StringComparison.OrdinalIgnoreCase);

    public static string GetUniqueConstraintMessage(DbUpdateException ex) =>
        "A record with this value already exists.";
}
```

---

## 17. Application Enums (`Enums/AppEnums.cs`)

Nested inside the `AppEnums` class:

| Enum                 | Values                                         |
| -------------------- | ---------------------------------------------- |
| `OperationStatus`    | `Ok=1`, `Error=2`, `ValidationError=3`         |
| `MsgType`            | `Success=1`, `Error=2`, `Warning=3`, `Info=4`  |
| `DataOrderDirection` | `Asc`, `Desc`                                  |
| `AuditType`          | `None=0`, `Create=1`, `Update=2`, `Delete=3`   |

---

## 18. Shared Constants (`Dtos/Common/SD.cs`)

```csharp
public class SD
{
    public static string ErrorOccured = "An error occurred. Please try again later.";
}
```

Use `SD.ErrorOccured` as the fallback generic error message in catch blocks.

---

## 19. Admin vs Public Query Convention

Features that serve both a public-facing API and an admin panel expose **two variants**:

| Variant    | Behavior                                                        | Cache key prefix |
| ---------- | --------------------------------------------------------------- | ---------------- |
| **Public** | Filters `IsActive = true`, applies date-window filters          | (none)           |
| **Admin**  | Returns all records regardless of status or date                | `admin:`         |

Naming pattern:
- `GetAll{FeatureName}Query` / `GetAll{FeatureName}AdminQuery`
- `Get{FeatureName}ByIdQuery` / `Get{FeatureName}ByIdAdminQuery`
- `Get{FeatureName}PagedQuery` / `Get{FeatureName}PagedAdminQuery`

---

## 20. Namespace Conventions

| Folder                                        | Namespace                                                          |
| --------------------------------------------- | ------------------------------------------------------------------ |
| `Features/{Feature}/Commands/Create/`         | `{Project}.Application.Features.{Feature}.Commands.Create`         |
| `Features/{Feature}/Commands/Update/`         | `{Project}.Application.Features.{Feature}.Commands.Update`         |
| `Features/{Feature}/Commands/Delete/`         | `{Project}.Application.Features.{Feature}.Commands.Delete`         |
| `Features/{Feature}/Queries/Get{Feature}ById/`| `{Project}.Application.Features.{Feature}.Queries.Get{Feature}ById`|
| `Features/{Feature}/Queries/` (response)      | `{Project}.Application.Features.{Feature}.Queries`                 |
| `Features/{Feature}/Events/`                  | `{Project}.Application.Features.{Feature}.Events`                  |
| `Interfaces/Common/`                          | `{Project}.Application.Interfaces.Common`                          |
| `Dtos/Pagination/`                            | `{Project}.Application.Dtos.Pagination`                            |
| `Dtos/Wrappers/`                              | `{Project}.Application.Dtos.Wrappers`                              |
| `Enums/`                                      | `{Project}.Application.Enums`                                      |

---

## 21. Adding a New Feature — Step-by-Step

1. **Create folder** `Features/{FeatureName}/`
2. **Cache keys** — `{FeatureName}CacheKeys.cs`: define `GetAll`, `GetById`, `GetPaged`, `All`
3. **Response record** — `Queries/{FeatureName}Response.cs`
4. **Mapping config** — `{FeatureName}MappingConfig.cs` implementing `IRegister`
5. **Commands**:
   - `Commands/Create/Create{FeatureName}Command.cs` — record + handler (`IRequest<IResponseWrapper>`, `IValidateMe`)
   - `Commands/Create/Create{FeatureName}CommandValidator.cs`
   - Repeat for Update / Delete
6. **Queries**:
   - `Queries/GetAll{FeatureName}/GetAll{FeatureName}Query.cs` — with cache
   - `Queries/Get{FeatureName}ById/Get{FeatureName}ByIdQuery.cs` — with cache
   - `Queries/Get{FeatureName}Paged/Get{FeatureName}PagedQuery.cs` + validator
   - Add `Admin` variants if the feature is also consumed by an admin panel (§19)
7. **Events** (optional) — `Events/{FeatureName}CreatedEvent.cs` + co-located handler
8. **`IApplicationDbContext`** — add `DbSet<{FeatureName}> {FeatureName}s { get; }`
9. **Domain** — confirm the entity exists in `{Project}.Domain/Entities/`
