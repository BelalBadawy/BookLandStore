# Tasks: Banner Management

**Input**: Design documents from `/specs/001-banner-management/`
**Prerequisites**: plan.md (required), spec.md, data-model.md, research.md

## Phase 1: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

- [x] T001 Create `Banner` entity in `BookLand.Domain/Entities/Banner.cs`
- [x] T002 Create `BannerConfiguration` in `BookLand.Infrastructure/Persistence/DbConfigurations/BannerConfiguration.cs`
- [x] T003 Generate EF Core Migration for Banner entity
- [x] T004 Apply database migration to update schema
- [x] T005 Create `BannerCacheKeys` in `BookLand.Application/Features/Banners/BannerCacheKeys.cs`
- [x] T006 Create `BannerMappingConfig` in `BookLand.Application/Features/Banners/BannerMappingConfig.cs`
- [x] T007 Add AppPermission constants and Identity seeder updates for Banner feature

**Checkpoint**: Foundation ready - user story implementation can now begin.

---

## Phase 2: User Story 1 - Core Banner Administration (Priority: P1)

**Goal**: Admins can create, edit, and soft-delete banners from the admin panel.
**Independent Test**: Can be fully tested by managing banner data through the API and verifying persistence/soft-deletions without storefront visibility.

- [ ] T008 [P] [US1] Implement `CreateBannerCommand` + Validator + Handler in `BookLand.Application/Features/Banners/Commands/Create/CreateBannerCommand.cs`
- [ ] T009 [P] [US1] Implement `UpdateBannerCommand` + Validator + Handler in `BookLand.Application/Features/Banners/Commands/Update/UpdateBannerCommand.cs`
- [ ] T010 [P] [US1] Implement `DeleteBannerCommand` + Validator + Handler in `BookLand.Application/Features/Banners/Commands/Delete/DeleteBannerCommand.cs`
- [ ] T011 [P] [US1] Implement `GetBannerByIdAdminQuery` in `BookLand.Application/Features/Banners/Queries/GetBannerByIdAdmin/GetBannerByIdAdminQuery.cs`
- [ ] T012 [P] [US1] Implement `GetAllBannersAdminQuery` in `BookLand.Application/Features/Banners/Queries/GetAllBannersAdmin/GetAllBannersAdminQuery.cs`
- [ ] T013 [P] [US1] Implement `GetBannersPagedAdminQuery` + Validator in `BookLand.Application/Features/Banners/Queries/GetBannersPagedAdmin/GetBannersPagedAdminQuery.cs`
- [ ] T014 [US1] Expose Admin Endpoints in `BookLand.API/Endpoints/BannerEndpoints.cs`
- [ ] T015 [P] [US1] Create `IBannerRepository` and `BannerRepository` in `BookLand.BlazorApp/Services/Repositories/`
- [ ] T016 [P] [US1] Define Admin UI Models (Create/Update/List DTOs) in `BookLand.BlazorApp/Models/Banners/`
- [ ] T017 [US1] Implement List, Create, and Edit Banner pages in `BookLand.BlazorApp/Pages/Admin/Banners/`

**Checkpoint**: At this point, User Story 1 should be fully functional and testable independently via Admin UI.

---

## Phase 3: User Story 2 - Image Upload & Validation (Priority: P1)

**Goal**: Admins can upload an image. System rejects >2MB or invalid types securely.
**Independent Test**: Attempting to save a banner via UI with a 3MB file fails with a clear message; saving with a 1MB PNG succeeds.

- [ ] T018 [US2] Update `CreateBannerCommandValidator` to enforce image size (<= 2MB) and valid types in `BookLand.Application/Features/Banners/Commands/Create/CreateBannerCommandValidator.cs`
- [ ] T019 [US2] Update `UpdateBannerCommandValidator` to enforce image limits in `BookLand.Application/Features/Banners/Commands/Update/UpdateBannerCommandValidator.cs`
- [ ] T020 [US2] Implement local file storage logic logic inside Command Handlers (saving to wwwroot and storing relative path).
- [ ] T021 [US2] Add client-side image validation (size/type) to `CreateBanner.razor` and `EditBanner.razor` in `BookLand.BlazorApp/Pages/Admin/Banners/`
- [ ] T022 [US2] Integrate file upload UI component into Blazor forms and bind to the backend API.

---

## Phase 4: User Story 3 - Storefront Rendering Rules (Priority: P2)

**Goal**: Customers only see active banners, sorted by DisplayOrder, within date range.
**Independent Test**: Paged queries from the storefront API only return active banners targeted to the requested page layout.

- [ ] T023 [P] [US3] Implement `GetBannerByIdQuery` in `BookLand.Application/Features/Banners/Queries/GetBannerById/GetBannerByIdQuery.cs`
- [ ] T024 [P] [US3] Implement `GetAllBannersQuery` enforcing active/visibility filters in `BookLand.Application/Features/Banners/Queries/GetAllBanners/GetAllBannersQuery.cs`
- [ ] T025 [P] [US3] Implement `GetBannersPagedQuery` enforcing Active, Target Page, Date, and DisplayOrder sorting in `BookLand.Application/Features/Banners/Queries/GetBannersPaged/GetBannersPagedQuery.cs`
- [ ] T026 [US3] Expose Public Storefront Endpoints (`/` and `/paged`) in `BookLand.API/Endpoints/BannerEndpoints.cs`

---

## Phase 5: User Story 4 - Automated Scheduling (Priority: P3)

**Goal**: Admins can set Start and End dates for automated visibility.
**Independent Test**: Saving a banner with an EndDate before StartDate triggers a validation failure.

- [ ] T027 [P] [US4] Add Date range validation (EndDate > StartDate) constraints to `CreateBannerCommandValidator` and `UpdateBannerCommandValidator`
- [ ] T028 [P] [US4] Update UI Models to ensure StartDate and EndDate constraints propagate to Blazor Validation messages
- [ ] T029 [US4] Integrate DatePicker components in `CreateBanner.razor` and `EditBanner.razor`

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: System cleanup and cross-verification.

- [ ] T030 Ensure all Write operations explicitly invalidate `BannerCacheKeys.All`
- [ ] T031 Test missing alt-text generation (Auto-map Title to alt-text in UI rendering)
- [ ] T032 Verify soft-deleted banners are entirely excluded from default EF Core queries (`ApplicationDbContext`)
