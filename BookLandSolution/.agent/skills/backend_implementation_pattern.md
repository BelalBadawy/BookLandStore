---
name: backend_implementation_pattern
description: Strict checklist and enforcement rules for implementing backend features in the BookLand solution (Clean Architecture, CQRS, MediatR).
---

# Backend Implementation Pattern (BookLand Solution)

This skill defines the **STRICT SOURCE OF TRUTH** for implementing backend features in the BookLand solution.
You must act as a compiler/linter. **Do NOT deviate.**

## 🚫 ABSOLUTE RULES

- **No Frontend**: Do not touch `.js`, `.css`, `.razor` (unless explicitly asked for separate frontend work).
- **No "Improvements"**: Follow the pattern exactly. Do not add "better" ways unless requested.
- **No Missing Files**: Create every file listed in the checklist for a new feature.

## � TASK CHECKLISTS (Copy & Use)

Use these checklists for every new feature. Replace `[FeatureName]` with the actual feature name (e.g., `Menu`).

### Phase 1: Domain & Infrastructure Layer

- [ ] **Domain Entity**
  - File: `BookLand.Domain/Entities/[FeatureName].cs`
  - Rule: Inherit from `AuditableEntity<int>` (or appropriate base).
  - Rule: Properties must have `public` setters or appropriate encapsulation.
- [ ] **Database Configuration**
  - File: `BookLand.Infrastructure/Persistence/DbConfigurations/[FeatureName]Configuration.cs`
  - Rule: Implement `IEntityTypeConfiguration<[FeatureName]>`.
  - Rule: Configure keys, constraints (`IsRequired`, `HasMaxLength`), and relationships.

### Phase 2: Application Layer - Configuration

- [ ] **Cache Keys**
  - File: `BookLand.Application/Features/[FeatureName]s/[FeatureName]CacheKeys.cs`
  - Rule: Static class with `All` property and specific key generation methods.
- [ ] **Mapping Configuration**
  - File: `BookLand.Application/Features/[FeatureName]s/[FeatureName]MappingConfig.cs`
  - Rule: Implement `IRegister` (Mapster). Map Entity -> Response/Dto.
- [ ] **Response DTO**
  - File: `BookLand.Application/Features/[FeatureName]s/Queries/[FeatureName]Response.cs`
  - Rule: `public record`.

### Phase 3: Application Layer - Write Operations (CQRS)

#### Create

- [ ] **Command**
  - File: `BookLand.Application/Features/[FeatureName]s/Commands/Create/Create[FeatureName]Command.cs`
  - Rule: `record` implementing `IRequest<IResponseWrapper>`, `IValidateMe`.
- [ ] **Validator**
  - File: `BookLand.Application/Features/[FeatureName]s/Commands/Create/Create[FeatureName]CommandValidator.cs`
  - Rule: `AbstractValidator<Create[FeatureName]Command>`.
- [ ] **Handler**
  - File: `BookLand.Application/Features/[FeatureName]s/Commands/Create/Create[FeatureName]Command.cs` (Nested)
  - Rule: Implement `IRequestHandler<Create[FeatureName]Command, IResponseWrapper>`.
  - Logic: Validate duplicates -> Map -> Save -> Invalidate Cache -> Return Success.

#### Update

- [ ] **Command**
  - File: `BookLand.Application/Features/[FeatureName]s/Commands/Update/Update[FeatureName]Command.cs`
  - Rule: `record` implementing `IRequest<IResponseWrapper>`, `IValidateMe`.
- [ ] **Validator**
  - File: `BookLand.Application/Features/[FeatureName]s/Commands/Update/Update[FeatureName]CommandValidator.cs`
  - Rule: `AbstractValidator<Update[FeatureName]Command>`.
- [ ] **Handler**
  - File: `BookLand.Application/Features/[FeatureName]s/Commands/Update/Update[FeatureName]Command.cs` (Nested)
  - Logic: Fetch -> Check Null -> Validate duplicates -> Map (`Adapt`) -> Save -> Invalidate Cache.

#### Delete

- [ ] **Command**
  - File: `BookLand.Application/Features/[FeatureName]s/Commands/Delete/Delete[FeatureName]Command.cs`
  - Rule: `record` implementing `IRequest<IResponseWrapper>`, `IValidateMe`.
- [ ] **Handler**
  - File: `BookLand.Application/Features/[FeatureName]s/Commands/Delete/Delete[FeatureName]Command.cs` (Nested)
  - Logic: Fetch -> Check Null -> Remove -> Save -> Invalidate Cache.

### Phase 4: Application Layer - Read Operations (CQRS)

- [ ] **Get By ID**
  - File: `BookLand.Application/Features/[FeatureName]s/Queries/Get[FeatureName]ById/Get[FeatureName]ByIdQuery.cs` (Record + Nested Handler)
- [ ] **Get All / List**
  - File: `BookLand.Application/Features/[FeatureName]s/Queries/GetAll[FeatureName]s/GetAll[FeatureName]sQuery.cs` (Record + Nested Handler)
- [ ] **Get Paged (With Filtering & Sorting)**
  - File: `BookLand.Application/Features/[FeatureName]s/Queries/Get[FeatureName]sPaged/Get[FeatureName]sPagedQuery.cs` (Class + Nested Handler)
  - Rule: Accept `PagedFilterRequest`.
  - Rule: Return `IResponseWrapper<PagedResult<[FeatureName]Response>>`.
  - Logic: Apply filters (`SearchTerm`, `IsActive`) -> Apply Sorting (switch expression) -> Paging (`Skip`/`Take`).

### Phase 5: API Layer

- [ ] **Endpoints**
  - File: `BookLand.API/Endpoints/[FeatureName]Endpoints.cs`
  - Rule: `public static class`.
  - Rule: Extension method `Map[FeatureName]Endpoints` for `IEndpointRouteBuilder`.
  - Rule: `app.MapGroup` with versioning.
  - Rule: `RequireAuthorization` with correct `AppPermission`.

---

## 🌊 IMPLEMENTATION FLOW SUMMARY

1.  **Define Domain**: Create Entity in `Domain`.
2.  **Configure DB**: Add `EntityTypeConfiguration` in `Infrastructure`.
3.  **Define DTOs**: Create `Response` records in `Application`.
4.  **Implement Commands**:
    - Create `Command` record + `Validator` + Nested `Handler`.
    - **Invalidate Cache** in handlers.
5.  **Implement Queries**:
    - Fetch from DB (NoTracking) + Map to DTO.
6.  **Expose API**:
    - Create `Endpoints` class + Map routes + Connect to MediatR.
    - Include `GET /paged` endpoint using `[AsParameters]` for `PagedFilterRequest`.

---

## ✅ FINAL VERIFICATION

- [ ] Did you register the MappingConfig?
- [ ] Did you invalidate cache in Command Handlers?
- [ ] Did you use `IValidateMe` marker interface on Commands?
- [ ] Did you add the `RequireAuthorization` to endpoints?
- [ ] Did you implement pagination using `PagedFilterRequest` and `PagedResult<T>`?
- [ ] Did you name the folders exactly `Commands/Create`, `Queries/Get...`, etc.?

# ✅ DYNAMIC FEATURE IMPLEMENTATION CHECKLIST

## INSTRUCTIONS FOR ANY AI

1. Replace all `[FeatureName]` with actual feature name (e.g., `Product`, `Book`)
2. Use EXACT file paths - do NOT deviate or skip
3. Check this checklist TWICE: before coding, after coding
4. Mark ✅ only when code is verified to exist AND passes validation

---

## PHASE 1: DOMAIN & INFRASTRUCTURE ✅

### 1.1 Domain Entity File

- **File Path:** `BookLand.Domain/Entities/[FeatureName].cs`
- **Validation:**
  - [ ] File exists at exact path
  - [ ] Class name: `public class [FeatureName]`
  - [ ] Inherits from: `BaseEntity<int>` (or `IFullEntity` if needed)
  - [ ] All properties have `public` getters and setters
  - [ ] Has XML documentation comments
  - [ ] Example: `public class Category : BaseEntity<int>, IFullEntity`

### 1.2 Database Configuration File

- **File Path:** `BookLand.Infrastructure/Persistence/DbConfigurations/[FeatureName]Configuration.cs`
- **Validation:**
  - [ ] File exists at exact path
  - [ ] Class name: `public class [FeatureName]Configuration`
  - [ ] Implements: `IEntityTypeConfiguration<[FeatureName]>`
  - [ ] `Configure(EntityTypeBuilder<[FeatureName]> builder)` method present
  - [ ] Sets table name: `builder.ToTable("[FeatureName]s");`
  - [ ] Configures primary key: `builder.HasKey(x => x.Id);`
  - [ ] All properties configured with constraints:
    - [ ] `IsRequired()` where needed
    - [ ] `HasMaxLength(XX)` where needed
    - [ ] Relationships configured with `HasOne()`, `HasMany()`

---

## PHASE 2: APPLICATION LAYER - CONFIGURATION ✅

### 2.1 Cache Keys File

- **File Path:** `BookLand.Application/Features/[FeatureName]s/[FeatureName]CacheKeys.cs`
- **Validation:**
  - [ ] File exists at exact path
  - [ ] Class name: `public static class [FeatureName]CacheKeys`
  - [ ] Contains: `public static IEnumerable<string> All` property
  - [ ] All cache key methods return `string` type
  - [ ] Follow naming: `"[featurename]:[action]:[filter]"`
  - [ ] Example: `public static string GetAll => "categories:all";`

### 2.2 Mapping Configuration File

- **File Path:** `BookLand.Application/Features/[FeatureName]s/[FeatureName]MappingConfig.cs`
- **Validation:**
  - [ ] File exists at exact path
  - [ ] Class name: `public class [FeatureName]MappingConfig`
  - [ ] Implements: `IRegister`
  - [ ] Method: `public void Register(TypeAdapterConfig config)`
  - [ ] Maps: `[FeatureName]` entity → `[FeatureName]Response` DTO
  - [ ] Uses: `config.NewConfig<[FeatureName], [FeatureName]Response>()`

### 2.3 Response DTO File

- **File Path:** `BookLand.Application/Features/[FeatureName]s/Queries/[FeatureName]Response.cs`
- **Validation:**
  - [ ] File exists at exact path
  - [ ] Declaration: `public record [FeatureName]Response(...)`
  - [ ] Contains all displayable entity properties
  - [ ] No methods/logic inside record
  - [ ] Example: `public record CategoryResponse(int Id, string Name, ...);`

---

## PHASE 3: WRITE OPERATIONS (CQRS COMMANDS) ✅

### 3.1 CREATE OPERATION

**Files in:** `BookLand.Application/Features/[FeatureName]s/Commands/Create/`

#### 3.1.1 Create Command

- **File:** `Create[FeatureName]Command.cs`
- **Validation:**
  - [ ] File exists at exact folder path
  - [ ] Record: `public record Create[FeatureName]Command(...)`
  - [ ] Implements: `IRequest<IResponseWrapper>, IValidateMe`
  - [ ] Constructor params = required fields
  - [ ] Nested class follows immediately
  - [ ] Example: `public record CreateCategoryCommand(string Name, string Slug) : IRequest<IResponseWrapper>, IValidateMe;`

#### 3.1.2 Create Validator

- **File:** `Create[FeatureName]CommandValidator.cs`
- **Validation:**
  - [ ] File exists in SAME folder as Create[FeatureName]Command.cs
  - [ ] Class: `public class Create[FeatureName]CommandValidator`
  - [ ] Inherits: `AbstractValidator<Create[FeatureName]Command>`
  - [ ] Constructor defines rules with `RuleFor()`
  - [ ] Each property has validation rules
  - [ ] Uses: `.NotEmpty()`, `.MaximumLength()`, `.Must()` etc.

#### 3.1.3 Create Handler (NESTED in Command file)

- **Location:** Inside `Create[FeatureName]Command.cs` file (same file)
- **Validation:**
  - [ ] Class: `public class Create[FeatureName]CommandHandler`
  - [ ] Implements: `IRequestHandler<Create[FeatureName]Command, IResponseWrapper>`
  - [ ] Method: `public async ValueTask<IResponseWrapper> Handle(Create[FeatureName]Command request, CancellationToken ct)`
  - [ ] Logic follows sequence:
    - [ ] Check for duplicates: `AnyAsync(o => o.Property == request.Property)`
    - [ ] Return fail if exists: `ResponseWrapper.Fail("...")`
    - [ ] Map to entity: `request.Adapt<[FeatureName]>()`
    - [ ] Add to DB: `AddAsync([featureName], ct)`
    - [ ] Save: `SaveChangesAsync(ct)`
    - [ ] Invalidate ALL cache: Loop through `[FeatureName]CacheKeys.All`
    - [ ] Return success: `ResponseWrapper.Success("...")`

### 3.2 UPDATE OPERATION

**Files in:** `BookLand.Application/Features/[FeatureName]s/Commands/Update/`

#### 3.2.1 Update Command

- **File:** `Update[FeatureName]Command.cs`
- **Validation:**
  - [ ] Record: `public record Update[FeatureName]Command(..., byte[] RowVersion)`
  - [ ] Implements: `IRequest<IResponseWrapper>, IValidateMe`
  - [ ] MUST include `int Id` (primary key)
  - [ ] MUST include `byte[] RowVersion` (for concurrency)

#### 3.2.2 Update Validator

- **File:** `Update[FeatureName]CommandValidator.cs`
- **Validation:**
  - [ ] File exists
  - [ ] Inherits: `AbstractValidator<Update[FeatureName]Command>`
  - [ ] Validates all properties like Create validator

#### 3.2.3 Update Handler (NESTED)

- **Location:** Inside `Update[FeatureName]Command.cs`
- **Validation:**
  - [ ] Class: `public class Update[FeatureName]CommandHandler`
  - [ ] Implements: `IRequestHandler<Update[FeatureName]Command, IResponseWrapper>`
  - [ ] Logic follows sequence:
    - [ ] Fetch existing: `FirstOrDefaultAsync(o => o.Id == request.Id, ct)`
    - [ ] Check null: `if (entity == null) return ResponseWrapper.Fail("...")`
    - [ ] Check duplicates (excluding self): `AnyAsync(o => o.Property == request.Property && o.Id != request.Id)`
    - [ ] Map: `request.Adapt(entity)` (modifies in-place)
    - [ ] Update: `_context.[FeatureName]s.Update(entity)`
    - [ ] Save: `SaveChangesAsync(ct)`
    - [ ] Invalidate cache: Loop through `[FeatureName]CacheKeys.All`
    - [ ] Return success

### 3.3 DELETE OPERATION

**Files in:** `BookLand.Application/Features/[FeatureName]s/Commands/Delete/`

#### 3.3.1 Delete Command

- **File:** `Delete[FeatureName]Command.cs`
- **Validation:**
  - [ ] Record: `public record Delete[FeatureName]Command(int Id)`
  - [ ] Implements: `IRequest<IResponseWrapper>, IValidateMe`
  - [ ] Only parameter: `int Id`

#### 3.3.2 Delete Validator

- **File:** `Delete[FeatureName]CommandValidator.cs`
- **Validation:**
  - [ ] File EXISTS (often forgotten!)
  - [ ] Class: `public class Delete[FeatureName]CommandValidator`
  - [ ] Inherits: `AbstractValidator<Delete[FeatureName]Command>`
  - [ ] Validates: `RuleFor(x => x.Id).GreaterThan(0).WithMessage("...")`

#### 3.3.3 Delete Handler (NESTED)

- **Location:** Inside `Delete[FeatureName]Command.cs`
- **Validation:**
  - [ ] Class: `public class Delete[FeatureName]CommandHandler`
  - [ ] Implements: `IRequestHandler<Delete[FeatureName]Command, IResponseWrapper>`
  - [ ] Logic follows sequence:
    - [ ] Validate ID: `if (request.Id == 0) return ResponseWrapper.Fail("...")`
    - [ ] Fetch: `FirstOrDefaultAsync(o => o.Id == request.Id, ct)`
    - [ ] Check null: `if (entity == null) return ResponseWrapper.Fail("...")`
    - [ ] Check constraints: (e.g., children exist) `AnyAsync(o => o.ParentId == request.Id)`
    - [ ] Remove: `_context.[FeatureName]s.Remove(entity)`
    - [ ] Save: `SaveChangesAsync(ct)`
    - [ ] Invalidate cache
    - [ ] Return success

---

## PHASE 4: READ OPERATIONS (CQRS QUERIES) ✅

### 4.1 Get By ID Query

- **File Path:** `BookLand.Application/Features/[FeatureName]s/Queries/Get[FeatureName]ById/Get[FeatureName]ByIdQuery.cs`
- **Validation:**
  - [ ] File exists at exact path
  - [ ] Record: `public record Get[FeatureName]ByIdQuery(int Id)`
  - [ ] Implements: `IRequest<IResponseWrapper<[FeatureName]Response>>`
  - [ ] Nested handler present
  - [ ] Handler uses: `AsNoTracking()` when fetching
  - [ ] Returns mapped DTO: `.Adapt<[FeatureName]Response>()`

### 4.2 Get All Query

- **File Path:** `BookLand.Application/Features/[FeatureName]s/Queries/GetAll[FeatureName]s/GetAll[FeatureName]sQuery.cs`
- **Validation:**
  - [ ] File exists at exact path
  - [ ] Record: `public record GetAll[FeatureName]sQuery`
  - [ ] Implements: `IRequest<IResponseWrapper<List<[FeatureName]Response>>>`
  - [ ] Nested handler present
  - [ ] Handler: Fetches all + orders by SortOrder + maps to list

### 4.3 Get Paged Query (WITH FILTERING & SORTING)

- **File Path:** `BookLand.Application/Features/[FeatureName]s/Queries/Get[FeatureName]sPaged/Get[FeatureName]sPagedQuery.cs`
- **Validation:**
  - [ ] File exists at exact path
  - [ ] **CLASS (not record):** `public class Get[FeatureName]sPagedQuery`
  - [ ] Implements: `IRequest<IResponseWrapper<PagedResult<[FeatureName]Response>>>, IValidateMe`
  - [ ] Property: `public PagedFilterRequest PagedFilterRequest { get; set; } = new();`
  - [ ] Nested handler present
  - [ ] Handler logic sequence:
    - [ ] Start: `AsNoTracking()` query
    - [ ] **Filtering Step:** Apply `SearchTerm` filter
    - [ ] **Filtering Step:** Apply `IsActive` filter (if applicable)
    - [ ] **Sorting Step:** Use switch expression on `SortBy` property
    - [ ] **Sorting Step:** Apply `SortDirection` (asc/desc)
    - [ ] **Pagination Step:** Apply `Skip((PageNumber - 1) * PageSize)`
    - [ ] **Pagination Step:** Apply `Take(PageSize)`
    - [ ] Return `PagedResult<[FeatureName]Response>` with total count

#### 4.3.1 Paged Query Validator

- **File:** `Get[FeatureName]sPagedQueryValidator.cs` (in same folder)
- **Validation:**
  - [ ] File exists
  - [ ] Inherits: `AbstractValidator<Get[FeatureName]sPagedQuery>`
  - [ ] Validates PagedFilterRequest properties

---

## PHASE 5: API ENDPOINTS ✅

### 5.1 Endpoints Class

- **File Path:** `BookLand.API/Endpoints/[FeatureName]Endpoints.cs`
- **Validation:**
  - [ ] File exists at exact path
  - [ ] Class: `public static class [FeatureName]Endpoints`
  - [ ] Extension method: `public static IEndpointRouteBuilder Map[FeatureName]Endpoints(this IEndpointRouteBuilder app)`

### 5.2 MapGroup Configuration

- **Validation:**
  - [ ] Uses: `app.MapGroup("api/v{version:apiVersion}/[featurename]s")`
  - [ ] Adds tags: `.WithTags("[FeatureName]s")`
  - [ ] Returns: `app` at end of method

### 5.3 GET Endpoints

- **GET List:**

  - [ ] Route: `/` (root)
  - [ ] Maps: `MapGet("/", async (...) => ...)`
  - [ ] Sends: `new GetAll[FeatureName]sQuery()`
  - [ ] Returns: `.Ok(response)` or `.BadRequest(response)`

- **GET By ID:**

  - [ ] Route: `/{id:int}`
  - [ ] Maps: `MapGet("{id:int}", async (int id, ISender sender) => ...)`
  - [ ] Sends: `new Get[FeatureName]ByIdQuery(id)`

- **GET Paged:**
  - [ ] Route: `/paged`
  - [ ] Maps: `MapGet("/paged", async ([AsParameters] PagedFilterRequest request, ...) => ...)`
  - [ ] Sends: `new Get[FeatureName]sPagedQuery { PagedFilterRequest = request }`
  - [ ] **CRITICAL:** Uses `[AsParameters]` attribute

### 5.4 POST Endpoint (Create)

- **Validation:**
  - [ ] Route: `/` (root)
  - [ ] Maps: `MapPost("/", async (Create[FeatureName]Command request, ISender sender) => ...)`
  - [ ] Authorization: `.RequireAuthorization(AppPermission.NameFor(AppService.XYZ, AppFeature.[FeatureName]s, AppAction.Create))`
  - [ ] Produces: Status 200 + 400

### 5.5 PUT Endpoint (Update)

- **Validation:**
  - [ ] Route: `/` (root)
  - [ ] Maps: `MapPut("/", async (Update[FeatureName]Command request, ...) => ...)`
  - [ ] Authorization: `.RequireAuthorization(AppPermission.NameFor(..., AppAction.Update))`

### 5.6 DELETE Endpoint

- **Validation:**
  - [ ] Route: `/{id:int}`
  - [ ] Maps: `MapDelete("{id:int}", async (int id, ISender sender) => ...)`
  - [ ] Sends: `new Delete[FeatureName]Command(id)`
  - [ ] Authorization: `.RequireAuthorization(AppPermission.NameFor(..., AppAction.Delete))`

### 5.7 Endpoint Registration

- **File Path:** `BookLand.API/Program.cs`
- **Validation:**
  - [ ] Call exists: `app.Map[FeatureName]Endpoints();`
  - [ ] Placed AFTER middleware setup
  - [ ] Placed BEFORE `app.Run();`

---

## ✅ FINAL VERIFICATION CHECKLIST

Before marking feature COMPLETE:

- [ ] **All files exist** at exact paths listed above
- [ ] **No file has been skipped** (especially Delete validators!)
- [ ] **No "improvements" added** (follow pattern exactly)
- [ ] **Duplicate handler naming** DOES NOT exist (e.g., `CreateCommandCommandHandler`)
- [ ] **All commands implement** `IValidateMe` interface
- [ ] **All validators exist** for Create, Update, DELETE commands
- [ ] **All handlers are nested** in command files (not separate classes)
- [ ] **Cache invalidation exists** in ALL write handlers
- [ ] **[AsParameters] used** for paged endpoint query binding
- [ ] **Paged query uses switch expression** for sorting
- [ ] **Authorization configured** on protected endpoints
- [ ] **MappingConfig registered** in ServiceCollection (check ServiceCollectionExtensions.cs)
- [ ] **Endpoint mapped** in Program.cs

---

## 🎯 TEMPLATE QUICK REFERENCE (For Copy-Paste)

### Delete Validator Template:

```csharp
namespace BookLand.Application.Features.[FeatureName]s.Commands.Delete
{
    public class Delete[FeatureName]CommandValidator : AbstractValidator<Delete[FeatureName]Command>
    {
        public Delete[FeatureName]CommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("[FeatureName] Id must be greater than 0.");
        }
    }
}
```

### Paged Query Template:

```csharp
namespace BookLand.Application.Features.[FeatureName]s.Queries.Get[FeatureName]sPaged
{
    public class Get[FeatureName]sPagedQuery : IRequest<IResponseWrapper<PagedResult<[FeatureName]Response>>>, IValidateMe
    {
        public PagedFilterRequest PagedFilterRequest { get; set; } = new();
    }

    public class Get[FeatureName]sPagedQueryHandler(IApplicationDbContext applicationDbContext)
        : IRequestHandler<Get[FeatureName]sPagedQuery, IResponseWrapper<PagedResult<[FeatureName]Response>>>
    {
        public async ValueTask<IResponseWrapper<PagedResult<[FeatureName]Response>>> Handle(Get[FeatureName]sPagedQuery request, CancellationToken ct)
        {
            var pagedFilter = request.PagedFilterRequest;
            var query = applicationDbContext.[FeatureName]s.AsNoTracking();

            // Filtering
            if (!string.IsNullOrWhiteSpace(pagedFilter.SearchTerm))
            {
                var term = pagedFilter.SearchTerm.Trim().ToLower();
                query = query.Where(x => x.Property.ToLower().Contains(term));
            }

            // Sorting
            query = pagedFilter.SortBy?.ToLower() switch
            {
                "name" => pagedFilter.SortDirection == "desc"
                    ? query.OrderByDescending(x => x.Name)
                    : query.OrderBy(x => x.Name),
                _ => query.OrderBy(x => x.Id)
            };

            // Pagination
            var totalCount = await query.CountAsync(ct);
            var items = await query
                .Skip((pagedFilter.PageNumber - 1) * pagedFilter.PageSize)
                .Take(pagedFilter.PageSize)
                .ProjectToType<[FeatureName]Response>()
                .ToListAsync(ct);

            return ResponseWrapper<PagedResult<[FeatureName]Response>>.Success(
                new PagedResult<[FeatureName]Response>(items, totalCount, pagedFilter.PageNumber, pagedFilter.PageSize)
            );
        }
    }
}
```
