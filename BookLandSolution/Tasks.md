# Category Feature Remediation Checklist

## P0 - Data Integrity and Correctness
- [ ] Enforce optimistic concurrency correctly in `UpdateCategoryCommandHandler`.
  - [ ] Stop mapping `RowVersion` directly with `request.Adapt(category)` in `BookLand.Application/Features/Categories/Commands/Update/UpdateCategoryCommand.cs`.
  - [ ] Set `OriginalValue` for `RowVersion` from request before save.
  - [ ] Return a clear conflict response/message for concurrency collisions.
- [ ] Add robust `ParentId` business validation for create/update.
  - [ ] Validate parent exists when `ParentId` is provided.
  - [ ] Prevent self-parent assignment (`Id == ParentId`).
  - [ ] Prevent cyclical hierarchies (ancestor traversal check).
  - [ ] Add explicit validation errors in validators or handlers.
- [ ] Add database-level uniqueness for category identity fields.
  - [ ] Add unique index(es) for normalized `Name` and normalized `Slug`.
  - [ ] Keep application-level duplicate checks but treat DB uniqueness as source of truth.
  - [ ] Handle unique-constraint violations gracefully in command handlers.

## P1 - Architecture and Reliability
- [ ] Replace fire-and-forget `Task.Run(..., ct)` domain notification publishing.
  - [ ] Remove request cancellation token dependency from background publish path.
  - [ ] Either publish in-request (awaited) or move to durable outbox/background queue pattern.
  - [ ] Add structured logging for publish failures.
- [ ] Introduce explicit authorization policy for `GET /categories/for-list`.
  - [ ] Decide whether endpoint is public (`AllowAnonymous`) or protected (`RequireAuthorization`).
  - [ ] Apply policy explicitly in `BookLand.API/Endpoints/CategoryEndpoints.cs`.
- [ ] Fix permission mismatch for admin details endpoint.
  - [ ] Change `GET /categories/{id}/admin` policy from `Create/Update` to include `Read` semantics.
  - [ ] Confirm UI claims align with backend endpoint policy.
- [ ] Define soft-delete access strategy for admin flows.
  - [ ] Decide whether admins can view deleted categories.
  - [ ] If yes, use `IgnoreQueryFilters()` on relevant admin queries with clear intent.
  - [ ] If no, document as explicit behavior and adjust UI/UX messaging.

## P1 - Separation of Concerns and API Contracts
- [ ] Align API response metadata with real payloads.
  - [ ] Update `POST /categories` OpenAPI metadata to `IResponseWrapper<int>`.
  - [ ] Add explicit status metadata for `/categories/for-list`.
- [ ] Align repository contracts with API response shapes.
  - [ ] Change `CreateAsync` return type from `ApiResponse<object>` to typed payload containing created id.
  - [ ] Evaluate `UpdateAsync`/`DeleteAsync` response typing consistency.

## P2 - Validation and UX Consistency
- [ ] Resolve frontend/backend validation mismatches.
  - [ ] Unify `Name` max length (`100` vs `150`) across backend and Blazor DTOs.
  - [ ] Unify `Slug` requiredness for update flow (`UpdateCategoryDto` vs backend validator).
- [ ] Add authorization checks on create/edit pages.
  - [ ] Enforce `Create` claim on `CreateCategory.razor`.
  - [ ] Enforce `Update` claim on `EditCategory.razor`.
  - [ ] Gate create button visibility in `CategoryList.razor` by `Create` claim.
- [ ] Prevent unnecessary JS interop calls.
  - [ ] Guard tooltip initialization in create/edit pages using `firstRender`.

## P2 - Query and Performance Improvements
- [ ] Remove non-sargable string matching patterns in duplicate/search checks.
  - [ ] Replace `ToUpper()/ToLower()` comparisons with normalized columns or DB collation-aware comparisons.
  - [ ] Ensure indexes can be used for name/slug lookup.
- [ ] Review cache strategy for empty results.
  - [ ] Decide whether empty lists should be cached to avoid repeated DB hits.
  - [ ] Apply consistently across `GetAll`, `GetAllAdmin`, and `GetAllForList`.

## P3 - Maintainability and Code Hygiene
- [ ] Normalize namespaces/folder structure in Category queries and validators.
  - [ ] Fix mismatches in `GetCategoryByIdAdmin`, `GetCategoriesPagedAdmin`, `GetCategoriesPagedQueryValidator`, and `GetAllCategoriesForList` namespace declarations.
- [ ] Remove unused usings/comments and dead code remnants.
  - [ ] Clean extra usings in query files.
  - [ ] Remove obsolete commented publish line in delete handler if no longer needed.
- [ ] Replace `Console.WriteLine` event handlers with `ILogger`.
  - [ ] Add structured logs and meaningful side effects or remove no-op handlers.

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
