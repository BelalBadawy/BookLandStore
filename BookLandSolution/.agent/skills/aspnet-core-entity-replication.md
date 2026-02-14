Skill: ASP.NET Core Entity Replication

1. Constraint Rules
- Strict Replication: Follow the patterns discovered in the Category analysis exactly.
- No Innovation: Do not introduce new libraries or patterns.
- Naming Convention: Replace Category with {NewEntityName} respecting singular/plural naming conventions found in the reference.
- Preserve Existing Quirks: Keep discovered namespace/validation/authorization quirks unless explicitly asked to fix them.
- Permission Contract: Keep permission naming as `Permission.{Service}.{Feature}.{Action}` and wire API/Blazor checks to that contract.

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
- Feature artifacts:
  - Cache keys: `CategoryCacheKeys`
  - Commands: Create, Update, Delete (+ validators for Create/Update)
  - Queries: GetAll, GetAllAdmin, GetAllForList, GetById, GetByIdAdmin, GetPaged, GetPagedAdmin (+ validators for paged queries)
  - Events: Created, Updated, Deleted notifications + handlers
- Exact quirks to replicate:
  - No dedicated delete validator file for `DeleteCategoryCommand`.
  - `GetCategoriesPagedQueryValidator` namespace is `BookLand.Application.Features.Categories.Queries.GetCategoriesFrontendPaged` (does not match folder name).
  - `GetCategoryByIdAdmin` file lives under `Queries/GetCategoryByIdAdmin` but uses namespace `...Queries.GetCategoryById`.
  - `GetAllCategoriesForListQuery.cs` includes extra/useless usings; keep unless cleanup is explicitly requested.
  - Create/Update/Delete handlers publish events with `Task.Run(...)` + scoped mediator (`IServiceScopeFactory`), fire-and-forget.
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
  - RowVersion concurrency handled by `[Timestamp]` annotation.
- Seeding:
  - Category seed data exists in `BookLand.Infrastructure/Persistence/Seeds/FeaturesDbSeeder.cs` (`SeedBookCategoriesAsync`), including hierarchy.
  - Seeder execution path: `ApplicationDbSeeder.SeedApplicationDatabaseAsync()` -> `featuresDbSeeder.SeedFeaturesDatabaseAsync()`.
- Category migration history to mirror:
  - `20260117183055_Initila-DB` (table + parent FK).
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
- Models:
  - `BookLand.BlazorApp/Models/Categories/*` (Create, Update, ById, List, Paged DTOs)
  - Exact validation mismatch to preserve: Blazor `CategoryDto`/`UpdateCategoryDto` use `StringLength(150)` for `Name`, while backend domain/validators use `100`.
- Permission usage:
  - Frontend claim constants in `BookLand.BlazorApp/Constants/AppPermissions.cs` use:
    - `Permission.Product.Categories.Read`
    - `Permission.Product.Categories.Create`
    - `Permission.Product.Categories.Update`
    - `Permission.Product.Categories.Delete`
  - `CategoryList.razor` enforces read/update/delete claims; Create/Edit pages do not perform claim checks.
- Registration:
  - In `BookLand.BlazorApp/Program.cs`:
    - `builder.Services.AddMemoryCache()`
    - typed `HttpClient` for `IApiClient`
    - `AddScoped<ICategoryRepository, CategoryRepository>()`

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
