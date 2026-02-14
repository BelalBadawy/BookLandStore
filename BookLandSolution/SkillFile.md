Skill: ASP.NET Core Entity Replication

1. Constraint Rules
- Strict Replication: Follow the patterns discovered in the Category analysis exactly.
- No Innovation: Do not introduce new libraries or patterns.
- Naming Convention: Replace Category with {NewEntityName} respecting singular/plural naming conventions found in the reference.
- Preserve Existing Quirks: Keep discovered namespace/validation/authorization quirks unless explicitly asked to fix them.
- Permission Contract: Keep permission naming as `Permission.{Service}.{Feature}.{Action}` and wire API/Blazor checks to that contract.
- Explicit Gap Decision: For every new entity, decide whether to preserve each known Category gap (strict parity) or intentionally fix it. Do not do silent fixes.

2. Layer-by-Layer Implementation Blueprint

Domain Layer
- Reference files:
  - `BookLand.Domain/Entities/Category.cs`
  - `BookLand.Domain/Common/BaseEntity.cs`
  - `BookLand.Domain/Interfaces/IFullEntity.cs`, `IAuditable.cs`, `ISoftDelete.cs`, `IDataConcurrency.cs`
- Entity pattern:
  - `public class Category : BaseEntity<int>, IFullEntity`
  - No custom constructors.
  - No domain event collection or domain-event methods on entity.
- Property pattern to replicate:
  - `Name` (`[StringLength(100)]`), `Slug` (`[StringLength(150)]`)
  - `ParentId` + self navigation (`Parent`, `Children`)
  - `IsActive`, `SortOrder`
  - Soft delete fields (`SoftDeleted`, `DeletedBy`, `DeletedAt`)
  - Audit fields (`CreatedBy`, `CreatedAt`, `LastModifiedBy`, `LastModifiedAt`)
  - Concurrency field (`[Timestamp] RowVersion`)
- Enums:
  - No Category-specific enum in Domain.

Application Layer
- Reference folder:
  - `BookLand.Application/Features/Categories/*`
- Architectural pattern:
  - CQRS with `Mediator` (`IRequest`, `IRequestHandler`, `INotification`)
  - FluentValidation via validators + `IValidateMe` + pipeline behavior
  - Mapster direct adaptation (`Adapt<T>`), no dedicated Category mapping profile class
  - DTOs as inline records in query files
- Interfaces/services used:
  - `IApplicationDbContext` (`DbSet<Category> Categories`)
  - `ICacheService`
  - `IResponseWrapper` / `ResponseWrapper`
  - `IServiceScopeFactory` + `IMediator` for fire-and-forget events
- Layer registration/wiring:
  - `BookLand.Application/ServiceCollectionExtensions.cs` registers:
    - `AddValidatorsFromAssembly(...)`
    - `AddMediator(... options.Namespace = "BookLand.Application")`
    - `ValidationPipelineBehavior<,>`
    - `AddMapster()`
- Feature artifacts:
  - Cache keys: `CategoryCacheKeys`
  - Commands: Create, Update, Delete (+ validators for Create/Update)
  - Queries: GetAll, GetAllAdmin, GetAllForList, GetById, GetByIdAdmin, GetPaged, GetPagedAdmin (+ validators for paged queries)
  - Events: Created, Updated, Deleted notifications + handlers
- Exact quirks to replicate:
  - No dedicated delete validator file for `DeleteCategoryCommand`.
  - `GetCategoriesPagedQueryValidator` namespace is `BookLand.Application.Features.Categories.Queries.GetCategoriesFrontendPaged` (does not match folder name).
  - `GetCategoryByIdAdmin` file lives under `Queries/GetCategoryByIdAdmin` but uses namespace `...Queries.GetCategoryById`.
  - Files under `Queries/GetCategoriesPagedAdmin/*` use namespace `...Queries.GetCategoriesAdminPaged` (folder/namespace mismatch), and handler class name is `GetCategoriesAdminPagedQueryHandler`.
  - `GetAllCategoriesForListQuery.cs` and `CategoryLookupDto.cs` live under `Queries/GetAllCategoriesForList/*` but use namespace `...Features.Categories.Queries`.
  - `GetAllCategoriesForListQuery.cs` includes extra/useless usings; keep unless cleanup is explicitly requested.
  - `GetAllCategoriesQuery.cs` also includes extra/useless usings and commented-out parent-name projection.
  - `DeleteCategoryCommand.cs` keeps a commented legacy publish line above the active `Task.Run(...)` publish block.
  - Create/Update/Delete handlers publish events with `Task.Run(...)` + scoped mediator (`IServiceScopeFactory`), fire-and-forget.
  - Public read queries (`GetAll`, `GetById`, `GetPaged`) enforce active categories (`IsActive`), while admin variants do not (or use optional `IsActive` filter).
  - Query cache is only set when results contain items (`Any()`); empty result sets are not cached.
  - Category event handlers currently only `Console.WriteLine(...)` (no business side-effects).
- Response/query model naming pattern:
  - Public: `CategoryListDto`, `CategoryDto`, `CategoryResponse`
  - Admin: `CategoryListAdminDto`, `CategoryAdminDto`, `CategoryAdminResponse`
  - Lookup/List helper: `CategoryLookupDto`

Infrastructure Layer
- Repository pattern (important):
  - No dedicated Category repository class in Infrastructure.
  - Persistence is done through `IApplicationDbContext` / `ApplicationDbContext`.
  - Application handlers query `_applicationDbContext.Categories` directly.
- Entity mapping:
  - `BookLand.Infrastructure/Persistence/DbConfigurations/CategoryConfiguration.cs`
  - `ToTable("Categories")`
  - `Id` int identity, `Name` required max 100, `Slug` required max 150, `SortOrder` default 0
  - Self relation with `ParentId` and `.OnDelete(DeleteBehavior.NoAction)`
- Constraints and behavior:
  - No unique DB index on Name/Slug (uniqueness checked in command handlers).
  - Soft-delete query filter auto-applied for `ISoftDelete` entities in `ApplicationDbContext` via `AddSoftDeleteQueryFilter()`.
  - Category admin/public query handlers do not call `IgnoreQueryFilters()`; soft-deleted categories stay hidden in all reads.
  - `AddSoftDeleteQueryFilter()` also auto-adds an index on `SoftDeleted` if missing.
  - `ApplicationDbContext.SaveChangesAsync()` auto-stamps audit fields for `IAuditable` and converts hard deletes into soft deletes for `ISoftDelete`.
  - RowVersion concurrency handled by `[Timestamp]` annotation.
- Seeding:
  - Category seed data exists in `BookLand.Infrastructure/Persistence/Seeds/FeaturesDbSeeder.cs` (`SeedBookCategoriesAsync`), including hierarchy.
  - Seeder is idempotent for categories: it exits early when any category row exists.
  - Seeder execution path: `ApplicationDbSeeder.SeedApplicationDatabaseAsync()` -> `featuresDbSeeder.SeedFeaturesDatabaseAsync()`.
  - Service registration path: `BookLand.Infrastructure/ServiceCollectionExtensions.cs` -> `AddDatabase(...)` registers `ApplicationDbContext`, `ApplicationDbSeeder`, `FeaturesDbSeeder`, and `IApplicationDbContext`.
- Category migration history to mirror:
  - `20260117183055_Initila-DB` (table + parent FK).
  - `20260117183055_Initila-DB` also creates `IX_Categories_ParentId`.
  - `20260117205239_AddCategorySoftDelete` (`SoftDeleted`, `DeletedBy`, `DeletedAt`, index on `SoftDeleted`).
  - `20260119083020_AddCategoryFullAuditTrial` (`CreatedAt`, `CreatedBy`, `LastModifiedAt`, `LastModifiedBy`, `RowVersion`).

API Layer
- Implementation type:
  - Minimal API endpoints (not MVC Controller).
  - File: `BookLand.API/Endpoints/CategoryEndpoints.cs`.
- Group and routes:
  - Group: `api/v{version:apiVersion}/categories`
  - Routes and verbs:
    - `GET /`
    - `GET /admin`
    - `GET /for-list`
    - `GET /paged`
    - `GET /paged/admin`
    - `GET /{id:int}`
    - `GET /{id:int}/admin`
    - `POST /`
    - `PUT /`
    - `DELETE /{id:int}`
- Injection and response pattern:
  - Inject `ISender` and `[AsParameters] PagedFilterRequest` in endpoint lambdas.
  - Return `Results.Ok(response)` when `IsSuccessful`, else `Results.BadRequest(response)`.
  - Attach `.Produces<IResponseWrapper...>()`.
- Authorization pattern:
  - Mix of `.AllowAnonymous()`, `.RequireAuthorization(AppPermission.NameFor(...))`, and custom `.RequirePermissions(...)`.
  - `/for-list` endpoint has no explicit `.AllowAnonymous()` or `.RequireAuthorization(...)`; keep as-is for strict parity.
  - `GET {id:int}/admin` uses custom `.RequirePermissions(PermissionOperator.Any, Create, Update)`.
- Exact quirks to replicate:
  - `CategoryEndpoints.cs` contains an unused using for `...Categories.Events`.
  - Create endpoint sends `IResponseWrapper<int>` but `.Produces<IResponseWrapper>` metadata is used.
  - Paged-admin endpoint uses fully-qualified type in `.Produces<IResponseWrapper<PagedResult<...CategoryAdminResponse>>>()`.
  - `/for-list` uses `.Produces<IResponseWrapper<List<CategoryLookupDto>>>()` without explicit status codes.
  - `GetCategoriesForList` endpoint is named with `.WithName("GetCategoriesForList")`.
- Endpoint registration:
  - `BookLand.API/Program.cs` maps via `app.MapCategoryEndpoints();`.

Blazor APP Layer
- UI pages:
  - `BookLand.BlazorApp/Pages/Admin/Categories/CategoryList.razor`
  - `BookLand.BlazorApp/Pages/Admin/Categories/CreateCategory.razor`
  - `BookLand.BlazorApp/Pages/Admin/Categories/EditCategory.razor`
- Client service/repository:
  - Interface: `BookLand.BlazorApp/Services/Repositories/ICategoryRepository.cs`
  - Implementation: `BookLand.BlazorApp/Services/Repositories/CategoryRepository.cs`
  - Dependencies: `IApiClient`, `IMemoryCache`, `ILoggingService`
  - API calls to `v1/categories...`, client cache invalidated after write operations
  - Cache keys: `categories_all`, `categories_admin_all`, `categories_lookup`; expiration `30` minutes.
  - Only list/lookup reads are cached; paged reads are always fetched from API.
  - Create/Update/Delete repository methods return `ApiResponse<object>`; created ID payload from API create response is not exposed via repository contract.
- Models:
  - `BookLand.BlazorApp/Models/Categories/*` (Create, Update, ById, List, Paged DTOs)
  - Exact validation mismatch to preserve: Blazor `CategoryDto`/`UpdateCategoryDto` use `StringLength(150)` for `Name`, while backend domain/validators use `100`.
  - Additional validation mismatch to preserve: `UpdateCategoryDto.Slug` is optional in Blazor, while backend `UpdateCategoryCommandValidator` requires non-empty `Slug`.
- Permission usage:
  - Frontend claim constants in `BookLand.BlazorApp/Constants/AppPermissions.cs` use:
    - `Permission.Product.Categories.Read`
    - `Permission.Product.Categories.Create`
    - `Permission.Product.Categories.Update`
    - `Permission.Product.Categories.Delete`
  - `CategoryList.razor` enforces read/update/delete claims; create button visibility is not gated by create claim.
  - Create/Edit pages do not perform claim checks.
  - `EditCategory.razor` excludes self from parent selector with `if (cat.Id != Id)`.
  - `CategoryList.razor` applies search debounce with `CancellationTokenSource` and disposes it via `IAsyncDisposable`.
  - `CreateCategory.razor` slug field is visually described as optional while model requires it (`[Required]`).
- Registration:
  - In `BookLand.BlazorApp/Program.cs`:
    - `builder.Services.AddMemoryCache()`
    - typed `HttpClient` for `IApiClient`
    - `AddScoped<ICategoryRepository, CategoryRepository>()`
- Verified Coverage Matrix (Granular)
  - Domain:
    - `BookLand.Domain/Entities/Category.cs`
  - Application:
    - `BookLand.Application/Features/Categories/CategoryCacheKeys.cs`
    - `BookLand.Application/Features/Categories/Commands/Create/*`
    - `BookLand.Application/Features/Categories/Commands/Update/*`
    - `BookLand.Application/Features/Categories/Commands/Delete/DeleteCategoryCommand.cs`
    - `BookLand.Application/Features/Categories/Queries/GetAllCategories/*`
    - `BookLand.Application/Features/Categories/Queries/GetCategoriesAdmin/*`
    - `BookLand.Application/Features/Categories/Queries/GetAllCategoriesForList/*`
    - `BookLand.Application/Features/Categories/Queries/GetCategoryById/*`
    - `BookLand.Application/Features/Categories/Queries/GetCategoryByIdAdmin/*`
    - `BookLand.Application/Features/Categories/Queries/GetCategoriesPaged/*`
    - `BookLand.Application/Features/Categories/Queries/GetCategoriesPagedAdmin/*`
    - `BookLand.Application/Features/Categories/Events/*`
    - `BookLand.Application/Interfaces/Common/IApplicationDbContext.cs`
    - `BookLand.Application/Behaviors/ValidationPipelineBehavior.cs`
    - `BookLand.Application/ServiceCollectionExtensions.cs`
  - Infrastructure:
    - `BookLand.Infrastructure/Persistence/DbConfigurations/CategoryConfiguration.cs`
    - `BookLand.Infrastructure/Persistence/Contexts/ApplicationDbContext.cs`
    - `BookLand.Infrastructure/Extensions/QueryExtensions.cs`
    - `BookLand.Infrastructure/Persistence/Seeds/FeaturesDbSeeder.cs`
    - `BookLand.Infrastructure/Persistence/Seeds/ApplicationDbSeeder.cs`
    - `BookLand.Infrastructure/ServiceCollectionExtensions.cs`
    - `BookLand.Infrastructure/Migrations/20260117183055_Initila-DB.cs`
    - `BookLand.Infrastructure/Migrations/20260117205239_AddCategorySoftDelete.cs`
    - `BookLand.Infrastructure/Migrations/20260119083020_AddCategoryFullAuditTrial.cs`
    - `BookLand.Infrastructure/Identity/Constants/AppPermission.cs`
    - `BookLand.Infrastructure/Identity/Constants/AppFeature.cs`
    - `BookLand.Infrastructure/Identity/Seeds/IdentityDbSeeder.cs`
  - API:
    - `BookLand.API/Endpoints/CategoryEndpoints.cs`
    - `BookLand.API/Extensions/AuthorizationExtensions.cs`
    - `BookLand.API/Program.cs`
    - `BookLand.API/StartUp.cs`
  - Blazor:
    - `BookLand.BlazorApp/Pages/Admin/Categories/*`
    - `BookLand.BlazorApp/Services/Repositories/ICategoryRepository.cs`
    - `BookLand.BlazorApp/Services/Repositories/CategoryRepository.cs`
    - `BookLand.BlazorApp/Models/Categories/*`
    - `BookLand.BlazorApp/Models/Pagination/PagedFilterRequest.cs`
    - `BookLand.BlazorApp/Constants/AppPermissions.cs`
    - `BookLand.BlazorApp/Program.cs`

Review Addendum: Potential Gaps (Exhaustive Audit)
- High: Optimistic concurrency is likely ineffective for stale client updates.
  - Evidence: `UpdateCategoryCommandHandler` loads current row by Id, then `request.Adapt(category)` and saves (`BookLand.Application/Features/Categories/Commands/Update/UpdateCategoryCommand.cs:28`, `BookLand.Application/Features/Categories/Commands/Update/UpdateCategoryCommand.cs:46`, `BookLand.Application/Features/Categories/Commands/Update/UpdateCategoryCommand.cs:50`).
  - Risk: stale `RowVersion` from client may not be validated as intended.
- High: `ParentId` integrity/business validation is missing in command handlers.
  - Evidence: Create/Update accept `ParentId` but do not validate parent existence, self-parenting, or cycle constraints (`BookLand.Application/Features/Categories/Commands/Create/CreateCategoryCommand.cs:8`, `BookLand.Application/Features/Categories/Commands/Update/UpdateCategoryCommand.cs:9`, `BookLand.Application/Features/Categories/Commands/Update/UpdateCategoryCommand.cs:45`).
  - Risk: runtime FK errors or inconsistent hierarchy.
- Medium: Fire-and-forget event publishing can drop notifications and hide failures.
  - Evidence: `Task.Run(..., ct)` with request cancellation token in create/update/delete handlers (`BookLand.Application/Features/Categories/Commands/Create/CreateCategoryCommand.cs:49`, `BookLand.Application/Features/Categories/Commands/Update/UpdateCategoryCommand.cs:67`, `BookLand.Application/Features/Categories/Commands/Delete/DeleteCategoryCommand.cs:51`).
  - Risk: canceled request or background exception can skip event side-effects.
- Medium: Empty result sets are not cached in all cached queries.
  - Evidence: cache set guarded by `if (categories != null && categories.Any())` in query handlers (`BookLand.Application/Features/Categories/Queries/GetAllCategories/GetAllCategoriesQuery.cs:51`, `BookLand.Application/Features/Categories/Queries/GetCategoriesAdmin/GetAllCategoriesAdminQuery.cs:48`, `BookLand.Application/Features/Categories/Queries/GetAllCategoriesForList/GetAllCategoriesForListQuery.cs:36`).
  - Risk: repeated DB hits when dataset is empty.
- Medium: Frontend/backend validation contract mismatch.
  - Evidence: backend name max `100` (`BookLand.Application/Features/Categories/Commands/Create/CreateCategoryCommandValidator.cs:11`), Blazor model name max `150` (`BookLand.BlazorApp/Models/Categories/CategoryDto.cs:8`, `BookLand.BlazorApp/Models/Categories/UpdateCategoryDto.cs:11`).
  - Risk: client accepts payload rejected by API.
- Medium: Update slug requiredness is inconsistent between UI model/form and backend validator.
  - Evidence: Blazor update model lacks `[Required]` on `Slug` (`BookLand.BlazorApp/Models/Categories/UpdateCategoryDto.cs:14`) and edit form presents slug as optional (`BookLand.BlazorApp/Pages/Admin/Categories/EditCategory.razor:56`), while backend requires non-empty slug (`BookLand.Application/Features/Categories/Commands/Update/UpdateCategoryCommandValidator.cs:18`).
  - Risk: edit form can submit/appear valid locally but fail backend validation.
- Medium: Authorization consistency gap in Blazor pages.
  - Evidence: permission checks exist in list page (`BookLand.BlazorApp/Pages/Admin/Categories/CategoryList.razor:185`) but are absent in create/edit pages (`BookLand.BlazorApp/Pages/Admin/Categories/CreateCategory.razor:108`, `BookLand.BlazorApp/Pages/Admin/Categories/EditCategory.razor:131`).
  - Risk: unauthorized navigation attempts rely on API denial only.
- Medium: Permission semantics mismatch on admin-by-id endpoint.
  - Evidence: `GET /{id:int}/admin` requires any of Create/Update instead of Read (`BookLand.API/Endpoints/CategoryEndpoints.cs:80`).
  - Risk: users with read-only category permission can list categories but cannot open admin details.
- Medium: `GET /for-list` endpoint has no explicit authorization/anonymous metadata.
  - Evidence: endpoint definition lacks `.AllowAnonymous()` and `.RequireAuthorization(...)` (`BookLand.API/Endpoints/CategoryEndpoints.cs:40`).
  - Risk: access policy depends on defaults and is less explicit.
- Low: API metadata inconsistency can mislead generated clients.
  - Evidence: create endpoint returns `IResponseWrapper<int>` but advertises `IResponseWrapper`, and `/for-list` omits explicit status-code metadata (`BookLand.API/Endpoints/CategoryEndpoints.cs:94`, `BookLand.API/Endpoints/CategoryEndpoints.cs:46`).
  - Risk: OpenAPI-driven clients may infer incomplete or less precise contracts.
- Medium: Tooltip initialization in create/edit pages runs on every render.
  - Evidence: `OnAfterRenderAsync` calls JS without `firstRender` guard (`BookLand.BlazorApp/Pages/Admin/Categories/CreateCategory.razor:113`, `BookLand.BlazorApp/Pages/Admin/Categories/EditCategory.razor:136`).
  - Risk: unnecessary repeated JS invocations.
- Medium: Hierarchy delete check depends on global soft-delete filter.
  - Evidence: child check uses filtered `Categories` set (`BookLand.Application/Features/Categories/Commands/Delete/DeleteCategoryCommand.cs:31`) and global filter excludes soft-deleted rows (`BookLand.Infrastructure/Extensions/QueryExtensions.cs:13`).
  - Risk: parent delete behavior differs when children are soft-deleted vs active.
- Medium: No admin read path exists for soft-deleted categories.
  - Evidence: global soft-delete filter is applied (`BookLand.Infrastructure/Extensions/QueryExtensions.cs:15`) and admin queries read directly from `_applicationDbContext.Categories` without `IgnoreQueryFilters()` (`BookLand.Application/Features/Categories/Queries/GetCategoryByIdAdmin/GetCategoryByIdAdmin.cs:28`, `BookLand.Application/Features/Categories/Queries/GetCategoriesPagedAdmin/GetCategoriesPagedAdminQuery.cs:29`).
  - Risk: operations like audit/review/restore of deleted categories are not possible through current category queries.
- Low: Permission wiring for Category is indirect and easy to miss when replicating.
  - Evidence: permissions are declared in constants and then assigned to roles in identity seeder (`BookLand.Infrastructure/Identity/Constants/AppPermission.cs:45`, `BookLand.Infrastructure/Identity/Seeds/IdentityDbSeeder.cs:121`).
  - Risk: new feature endpoints can appear correctly protected but remain inaccessible until permission constants + role claims are seeded.
- Low: Discoverability/maintainability quirks.
  - Evidence: namespace/folder mismatches exist in paged validator (`BookLand.Application/Features/Categories/Queries/GetCategoriesPaged/GetCategoriesPagedQueryValidator.cs:4`), admin by-id query (`BookLand.Application/Features/Categories/Queries/GetCategoryByIdAdmin/GetCategoryByIdAdmin.cs:4`), paged-admin query (`BookLand.Application/Features/Categories/Queries/GetCategoriesPagedAdmin/GetCategoriesPagedAdminQuery.cs:4`), and for-list query files (`BookLand.Application/Features/Categories/Queries/GetAllCategoriesForList/GetAllCategoriesForListQuery.cs:7`, `BookLand.Application/Features/Categories/Queries/GetAllCategoriesForList/CategoryLookupDto.cs:1`).
  - Risk: reduced codebase clarity and searchability.
- Low: No automated tests were found for the Category feature flow.
  - Evidence: repository scan shows Category implementation files but no Category-focused test files in the solution.
  - Risk: regressions in validation, permission wiring, and query behavior are more likely to reach runtime.

3. Code Templates

Placeholders
- `{NewEntity}`: singular PascalCase, e.g. `Brand`
- `{NewEntities}`: plural PascalCase, e.g. `Brands`
- `{newEntity}`: singular lower-case, e.g. `brand`
- `{newEntities}`: plural lower-case, e.g. `brands`

```csharp
// Domain: BookLand.Domain/Entities/{NewEntity}.cs
using BookLand.Domain.Interfaces;

namespace BookLand.Domain.Entities
{
    public class {NewEntity} : BaseEntity<int>, IFullEntity
    {
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(150)]
        public string Slug { get; set; } = string.Empty;

        public int? ParentId { get; set; }
        public virtual {NewEntity}? Parent { get; set; }
        public virtual ICollection<{NewEntity}> Children { get; set; } = new HashSet<{NewEntity}>();

        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }

        public bool SoftDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedAt { get; set; }

        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? LastModifiedBy { get; set; }
        public DateTime? LastModifiedAt { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
```

```csharp
// Application: BookLand.Application/Features/{NewEntities}/{NewEntity}CacheKeys.cs
namespace BookLand.Application.Features.{NewEntities}
{
    public static class {NewEntity}CacheKeys
    {
        public static string GetAll => "{newEntities}:all";
        public static string GetAllAdmin => "{newEntities}:allAdmin";
        public static string GetAllForList => "{newEntities}:allForList";

        public static IEnumerable<string> All =>
            new[] { GetAll, GetAllAdmin, GetAllForList };
    }
}
```

```csharp
// Application: Commands/Create/Create{NewEntity}Command.cs
using BookLand.Application.Features.{NewEntities}.Events;
using BookLand.Application.Interfaces.Common;
using Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace BookLand.Application.Features.{NewEntities}.Commands.Create
{
    public record Create{NewEntity}Command(
        string Name,
        string Slug,
        int? ParentId,
        bool IsActive,
        int SortOrder
    ) : IRequest<IResponseWrapper<int>>, IValidateMe;

    public class Create{NewEntity}CommandHandler(
        IApplicationDbContext applicationDbContext,
        ICacheService cacheService,
        IServiceScopeFactory serviceScopeFactory)
        : IRequestHandler<Create{NewEntity}Command, IResponseWrapper<int>>
    {
        public async ValueTask<IResponseWrapper<int>> Handle(Create{NewEntity}Command request, CancellationToken ct)
        {
            if (await applicationDbContext.{NewEntities}.AnyAsync(o => o.Name.ToUpper() == request.Name.Trim().ToUpper(), ct))
                return ResponseWrapper<int>.Fail("{NewEntity} with this name already exists.");

            if (await applicationDbContext.{NewEntities}.AnyAsync(o => o.Slug.ToUpper() == request.Slug.Trim().ToUpper(), ct))
                return ResponseWrapper<int>.Fail("{NewEntity} with this slug already exists.");

            var entity = request.Adapt<{NewEntity}>();
            await applicationDbContext.{NewEntities}.AddAsync(entity, ct);
            await applicationDbContext.SaveChangesAsync(ct);

            foreach (var key in {NewEntity}CacheKeys.All) cacheService.Remove(key);

            var id = entity.Id;
            _ = Task.Run(async () =>
            {
                await using var scope = serviceScopeFactory.CreateAsyncScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                await mediator.Publish(new {NewEntity}CreatedEvent(id));
            }, ct);

            return ResponseWrapper<int>.Success(entity.Id, "{NewEntity} created successfully.");
        }
    }
}
```

```csharp
// Application: Commands/Create/Create{NewEntity}CommandValidator.cs
namespace BookLand.Application.Features.{NewEntities}.Commands.Create
{
    public class Create{NewEntity}CommandValidator : AbstractValidator<Create{NewEntity}Command>
    {
        public Create{NewEntity}CommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Slug).NotEmpty().MaximumLength(150);
            RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
        }
    }
}
```

```csharp
// Application: Commands/Update/Update{NewEntity}Command.cs + validator pattern
public record Update{NewEntity}Command(
    int Id, string Name, string Slug, int? ParentId, bool IsActive, int SortOrder, byte[] RowVersion
) : IRequest<IResponseWrapper>, IValidateMe;

// Handler logic sequence (replicate exactly):
// 1) Find entity by Id.
// 2) Duplicate checks for Name/Slug excluding same Id.
// 3) request.Adapt(entity).
// 4) Update + SaveChangesAsync with DbUpdateConcurrencyException catch.
// 5) Invalidate {NewEntity}CacheKeys.All.
// 6) Fire-and-forget {NewEntity}UpdatedEvent via IServiceScopeFactory + IMediator.
```

```csharp
// Application: Commands/Delete/Delete{NewEntity}Command.cs
public record Delete{NewEntity}Command(int Id) : IRequest<IResponseWrapper>, IValidateMe;

// Handler logic sequence (replicate exactly):
// 1) Guard request.Id != 0.
// 2) Find entity by Id.
// 3) Guard no children: AnyAsync(o => o.ParentId == request.Id).
// 4) Remove + SaveChangesAsync (soft delete is handled by DbContext).
// 5) Invalidate cache keys.
// 6) Publish {NewEntity}DeletedEvent fire-and-forget.
```

```csharp
// Application: Query DTO/handler style (inline records, manual Select projections)
public record {NewEntity}ListDto(int Id, string Name, string Slug, int? ParentId, int SortOrder);
public record {NewEntity}AdminDto(int Id, string Name, string Slug, int? ParentId, string? ParentName, bool IsActive, byte[] RowVersion, int SortOrder);
public record {NewEntity}LookupDto(int Id, string Name);

// Paged query class pattern:
public class Get{NewEntities}PagedQuery : IRequest<IResponseWrapper<PagedResult<{NewEntity}Response>>>, IValidateMe
{
    public PagedFilterRequest PagedFilterRequest { get; set; } = new();
}

// Sorting switch pattern:
// "name", "slug", "sortorder", "id", default => sort by SortOrder then Name.
```

```csharp
// Application: events ({NewEntity}CreatedEvent / Updated / Deleted)
namespace BookLand.Application.Features.{NewEntities}.Events
{
    public class {NewEntity}CreatedEvent : INotification
    {
        public {NewEntity}CreatedEvent(int id) { {NewEntity}Id = id; }
        public int {NewEntity}Id { get; }
    }

    public class {NewEntity}CreatedEventHandler : INotificationHandler<{NewEntity}CreatedEvent>
    {
        public async ValueTask Handle({NewEntity}CreatedEvent notification, CancellationToken cancellationToken)
            => Console.WriteLine("{NewEntity}CreatedEvent: " + notification.{NewEntity}Id);
    }
}
```

```csharp
// Infrastructure: BookLand.Infrastructure/Persistence/DbConfigurations/{NewEntity}Configuration.cs
using BookLand.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookLand.Infrastructure.Persistence.DbConfigurations
{
    public class {NewEntity}Configuration : IEntityTypeConfiguration<{NewEntity}>
    {
        public void Configure(EntityTypeBuilder<{NewEntity}> builder)
        {
            builder.ToTable("{NewEntities}");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).IsRequired().ValueGeneratedOnAdd().HasColumnType("int");
            builder.Property(x => x.Name).IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
            builder.Property(x => x.Slug).IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
            builder.Property(x => x.ParentId);
            builder.Property(x => x.IsActive).IsRequired();
            builder.Property(x => x.SortOrder).IsRequired().HasDefaultValue(0);

            builder.HasOne(x => x.Parent)
                   .WithMany(x => x.Children)
                   .HasForeignKey(x => x.ParentId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
```

```csharp
// API: BookLand.API/Endpoints/{NewEntity}Endpoints.cs (minimal API pattern)
public static class {NewEntity}Endpoints
{
    public static IEndpointRouteBuilder Map{NewEntity}Endpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/v{version:apiVersion}/{newEntities}")
                       .WithTags("{NewEntities}");

        // GET /, GET /admin, GET /for-list, GET /paged, GET /paged/admin
        // GET /{id:int}, GET /{id:int}/admin
        // POST /, PUT /, DELETE /{id:int}
        // All endpoints: sender.Send(...) then Results.Ok/Results.BadRequest.
        // Keep same authorization style as Category.

        return app;
    }
}
```

```csharp
// Backend permission constants pattern
// BookLand.Infrastructure/Identity/Constants/AppFeature.cs
public const string {NewEntities} = nameof({NewEntities});

// BookLand.Infrastructure/Identity/Constants/AppPermission.cs (AppPermissions._all)
new (AppService.Product, AppFeature.{NewEntities}, AppAction.Create, "Create {NewEntities}"),
new (AppService.Product, AppFeature.{NewEntities}, AppAction.Read, "Read {NewEntities}"),
new (AppService.Product, AppFeature.{NewEntities}, AppAction.Update, "Update {NewEntities}"),
new (AppService.Product, AppFeature.{NewEntities}, AppAction.Delete, "Delete {NewEntities}");
```

```csharp
// Blazor permission constants pattern
public static class AppPermissions
{
    public const string ClaimType = "permission";

    public static class {NewEntities}
    {
        public const string Read = "Permission.Product.{NewEntities}.Read";
        public const string Create = "Permission.Product.{NewEntities}.Create";
        public const string Update = "Permission.Product.{NewEntities}.Update";
        public const string Delete = "Permission.Product.{NewEntities}.Delete";
    }
}
```

```csharp
// Blazor: I{NewEntity}Repository and {NewEntity}Repository
// Keep same method set as Category:
// GetAllAsync, GetAllAdminAsync, GetByIdAsync, GetByIdAdminAsync, GetForListAsync,
// CreateAsync, UpdateAsync, DeleteAsync, Get{NewEntities}PagedAsync, Get{NewEntities}PagedAdminAsync.
// Use IApiClient + IMemoryCache + ILoggingService, with cache invalidation on create/update/delete.
```

```csharp
// Blazor Program.cs registration
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<IApiClient, ApiClient>(client =>
{
    var baseAddress = builder.Configuration["BaseAddress"];
    client.BaseAddress = !string.IsNullOrEmpty(baseAddress)
        ? new Uri(baseAddress)
        : new Uri(builder.HostEnvironment.BaseAddress);
});
builder.Services.AddScoped<BlazorApp.Services.Repositories.I{NewEntity}Repository,
                           BlazorApp.Services.Repositories.{NewEntity}Repository>();
```

```razor
@* Blazor Razor pages pattern *@
@* /admin/{newEntities} list page: QuickGrid + server-side paging + filter + permission-gated actions *@
@* /admin/{newEntities}/create page: EditForm -> repository.CreateAsync -> success toast -> navigate list *@
@* /admin/{newEntities}/edit/{id} page: load by id admin + parent list -> UpdateAsync with RowVersion *@
```

4. Canonical Backend Checklist Addendum (Imported from Skills.txt)

Absolute Rules (Backend-only scope)
- No Frontend: Do not edit `.js`, `.css`, `.razor` unless user explicitly asks for frontend work.
- No "Improvements": Follow the selected pattern exactly; avoid silent refactors.
- No Missing Files: Create every required file in the selected checklist.

Phase Checklist (Canonical Source)
- Phase 1 (Domain + Infrastructure):
  - `BookLand.Domain/Entities/{NewEntity}.cs`
  - `BookLand.Infrastructure/Persistence/DbConfigurations/{NewEntity}Configuration.cs`
- Phase 2 (Application Configuration):
  - `BookLand.Application/Features/{NewEntities}/{NewEntity}CacheKeys.cs`
  - `BookLand.Application/Features/{NewEntities}/{NewEntity}MappingConfig.cs` implementing `IRegister` (when using canonical backend pattern).
  - Response DTO file: `BookLand.Application/Features/{NewEntities}/Queries/{NewEntity}Response.cs` as `public record` (when using canonical backend pattern).
- Phase 3 (Write CQRS):
  - Create/Update/Delete command files with nested handlers.
  - Create + Update validators are mandatory.
  - Delete validator is mandatory in canonical mode; for strict Category parity, use Explicit Gap Decision before adding/removing it.
  - Update command must include `byte[] RowVersion` for concurrency handling.
- Phase 4 (Read CQRS):
  - Get By ID query file is mandatory.
  - Get All / List query file is mandatory.
  - Get Paged query file is mandatory.
  - Paged query must use filtering + sorting via switch expression + `Skip`/`Take`.
  - Paged query validator file is mandatory.
  - Prefer `AsNoTracking()` for read handlers.
- Phase 5 (API):
  - Endpoint extension class in `BookLand.API/Endpoints/{NewEntity}Endpoints.cs`.
  - `MapGroup("api/v{version:apiVersion}/{newEntities}")` + tags + route mapping.
  - Use `[AsParameters] PagedFilterRequest` for paged endpoints.
  - Apply authorization (`RequireAuthorization`/permission contract) on protected routes.
  - Register endpoint mapping in `BookLand.API/Program.cs` before `app.Run();`.

Implementation Flow Summary (Canonical)
1. Define Domain entity.
2. Configure EF mapping.
3. Define DTOs/cache keys/mapping config (per chosen mode).
4. Implement write commands + validators + cache invalidation.
5. Implement read queries + pagination/filter/sort behavior.
6. Expose endpoints and wire MediatR.

Final Verification Checklist
- Mapping configuration is registered (if canonical mapping-config mode is chosen).
- All write handlers invalidate all feature cache keys.
- All commands use `IValidateMe` as required by the selected pattern.
- Required validators exist (including delete + paged-query validators in canonical mode).
- `[AsParameters]` is used for paged endpoint binding.
- Paged query returns `PagedResult<T>` and uses switch-expression sorting.
- Endpoint authorization and Program.cs registration are complete.

Canonical Templates Missing in Prior Version

```csharp
// Canonical delete validator template (use in canonical mode)
public class Delete{NewEntity}CommandValidator : AbstractValidator<Delete{NewEntity}Command>
{
    public Delete{NewEntity}CommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("{NewEntity} Id must be greater than 0.");
    }
}
```

```csharp
// Canonical paged query validator template
public class Get{NewEntities}PagedQueryValidator : AbstractValidator<Get{NewEntities}PagedQuery>
{
    public Get{NewEntities}PagedQueryValidator()
    {
        RuleFor(x => x.PagedFilterRequest.PageNumber).GreaterThan(0);
        RuleFor(x => x.PagedFilterRequest.PageSize).GreaterThan(0);
    }
}
```

Conflict Rule
- If a canonical checklist item conflicts with strict Category parity quirks, apply the existing Explicit Gap Decision rule and state whether the gap is preserved or intentionally fixed.
