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
