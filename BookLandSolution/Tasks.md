# Category Feature Remediation Checklist

## P0 - Data Integrity and Correctness
- [x] Enforce optimistic concurrency correctly in `UpdateCategoryCommandHandler`.
  - [x] Stop mapping `RowVersion` directly with `request.Adapt(category)` in `BookLand.Application/Features/Categories/Commands/Update/UpdateCategoryCommand.cs`.
  - [x] Set `OriginalValue` for `RowVersion` from request before save.
  - [x] Return a clear conflict response/message for concurrency collisions.
- [x] Add robust `ParentId` business validation for create/update.
  - [x] Validate parent exists when `ParentId` is provided.
  - [x] Prevent self-parent assignment (`Id == ParentId`).
  - [x] Prevent cyclical hierarchies (ancestor traversal check).
  - [x] Add explicit validation errors in validators or handlers.
- [x] Add database-level uniqueness for category identity fields.
  - [x] Add unique index(es) for normalized `Name` and normalized `Slug`.
  - [x] Keep application-level duplicate checks but treat DB uniqueness as source of truth.
  - [x] Handle unique-constraint violations gracefully in command handlers.

## P1 - Architecture and Reliability
- [x] Replace fire-and-forget `Task.Run(..., ct)` domain notification publishing.
  - [x] Remove request cancellation token dependency from background publish path.
  - [x] Either publish in-request (awaited) or move to durable outbox/background queue pattern.
  - [x] Add structured logging for publish failures.
- [x] Introduce explicit authorization policy for `GET /categories/for-list`.
  - [x] Decide whether endpoint is public (`AllowAnonymous`) or protected (`RequireAuthorization`).
  - [x] Apply policy explicitly in `BookLand.API/Endpoints/CategoryEndpoints.cs`.
- [x] Fix permission mismatch for admin details endpoint.
  - [x] Change `GET /categories/{id}/admin` policy from `Create/Update` to include `Read` semantics.
  - [x] Confirm UI claims align with backend endpoint policy.
- [x] Define soft-delete access strategy for admin flows.
  - [x] Decide whether admins can view deleted categories.
  - [ ] If yes, use `IgnoreQueryFilters()` on relevant admin queries with clear intent.
  - [x] If no, document as explicit behavior and adjust UI/UX messaging.

## P1 - Separation of Concerns and API Contracts
- [x] Align API response metadata with real payloads.
  - [x] Update `POST /categories` OpenAPI metadata to `IResponseWrapper<int>`.
  - [x] Add explicit status metadata for `/categories/for-list`.
- [x] Align repository contracts with API response shapes.
  - [x] Change `CreateAsync` return type from `ApiResponse<object>` to typed payload containing created id.
  - [x] Evaluate `UpdateAsync`/`DeleteAsync` response typing consistency.

## P2 - Validation and UX Consistency
- [x] Resolve frontend/backend validation mismatches.
  - [x] Unify `Name` max length (`100` vs `150`) across backend and Blazor DTOs.
  - [x] Unify `Slug` requiredness for update flow (`UpdateCategoryDto` vs backend validator).
- [x] Add authorization checks on create/edit pages.
  - [x] Enforce `Create` claim on `CreateCategory.razor`.
  - [x] Enforce `Update` claim on `EditCategory.razor`.
  - [x] Gate create button visibility in `CategoryList.razor` by `Create` claim.
- [x] Prevent unnecessary JS interop calls.
  - [x] Guard tooltip initialization in create/edit pages using `firstRender`.

## P2 - Query and Performance Improvements
- [x] Remove non-sargable string matching patterns in duplicate/search checks.
  - [x] Replace `ToUpper()/ToLower()` comparisons with normalized columns or DB collation-aware comparisons.
  - [x] Ensure indexes can be used for name/slug lookup.
- [x] Review cache strategy for empty results.
  - [x] Decide whether empty lists should be cached to avoid repeated DB hits.
  - [x] Apply consistently across `GetAll`, `GetAllAdmin`, and `GetAllForList`.

## P3 - Maintainability and Code Hygiene
- [x] Normalize namespaces/folder structure in Category queries and validators.
  - [x] Fix mismatches in `GetCategoryByIdAdmin`, `GetCategoriesPagedAdmin`, `GetCategoriesPagedQueryValidator`, and `GetAllCategoriesForList` namespace declarations.
- [x] Remove unused usings/comments and dead code remnants.
  - [x] Clean extra usings in query files.
  - [x] Remove obsolete commented publish line in delete handler if no longer needed.
- [x] Replace `Console.WriteLine` event handlers with `ILogger`.
  - [x] Add structured logs and meaningful side effects or remove no-op handlers.

## P3 - Tests
- [ ] Add application tests for category commands and queries.
  - [ ] Concurrency conflict tests for update.
  - [ ] Parent validation tests (missing parent, self-parent, cycle).
  - [ ] Duplicate name/slug tests including race-condition path.
  - [ ] Soft-delete behavior tests for admin/public queries.
- [ ] Add API authorization tests for category endpoints.
  - [ ] Verify policy behavior for `/admin`, `/for-list`, `/{id}/admin`, and write endpoints.
- [ ] Add Blazor/component or integration tests for category admin pages.
  - [ ] Claim gating behavior.
  - [ ] Validation consistency and submit error handling.
