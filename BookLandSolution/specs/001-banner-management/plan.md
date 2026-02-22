# Implementation Plan: Banner Management

**Branch**: `001-banner-management` | **Date**: 2026-02-22 | **Spec**: [spec.md](./spec.md)
**Input**: Feature specification from `/specs/001-banner-management/spec.md`

## Summary

Build a Banner Management feature for the BookLandStore e-commerce application. This includes creating a new `Banner` entity, the CQRS backend commands/queries following the BookLand solution pattern, Minimal APIs to serve them, and Blazor Web App (WASM) components for the admin panel to manage banners (create, update, soft-delete, list, and image uploads).

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: MediatR, Mapster, FluentValidation, EF Core, Blazor
**Storage**: SQL Server via Entity Framework Core (Database records), Local/Server File System for Images (wwwroot via API).
**Testing**: Not explicitly requested; rely on manual QA for MVP unless standard tests are present.
**Target Platform**: .NET server backend / Web browser frontend
**Project Type**: Minimal API + Blazor WASM
**Performance Goals**: N/A
**Constraints**: Enforce 2MB image limit and type checks via both client-side and server-side validation.
**Scale/Scope**: Single new entity `Banner` interacting with frontend UI and backend admin flows.

## Constitution Check

_GATE: Must pass before Phase 0 research. Re-check after Phase 1 design._

- [x] Validates strict Architectural Boundaries (Domain, App, Infra, API, Blazor)
- [x] Confirms CQRS separation for all data operations
- [x] Conforms exactly to `backend_implementation_pattern.txt` checklists
- [x] Incorporates AuditableEntity/SoftDelete mechanics
- [x] Plans for Cache invalidation on all Write operations

## Project Structure

### Documentation (this feature)

```text
specs/001-banner-management/
├── plan.md              # This file
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output
└── tasks.md             # Phase 2 output
```

### Source Code (repository root)

```text
# BookLand Standard Multi-Project Structure
BookLand.Domain/
├── Entities/Banner.cs
BookLand.Infrastructure/
├── Persistence/DbConfigurations/BannerConfiguration.cs
BookLand.Application/
├── Features/Banners/
│   ├── Commands/Create/CreateBannerCommand.cs
│   ├── Commands/Update/UpdateBannerCommand.cs
│   ├── Commands/Delete/DeleteBannerCommand.cs
│   ├── Queries/GetBannersPaged/GetBannersPagedQuery.cs
│   ├── Queries/GetBannersPagedAdmin/GetBannersPagedAdminQuery.cs
│   ├── Queries/GetBannerById/GetBannerByIdQuery.cs
│   ├── Queries/GetBannerByIdAdmin/GetBannerByIdAdminQuery.cs
│   ├── Queries/GetAllBanners/GetAllBannersQuery.cs
│   ├── Queries/GetAllBannersAdmin/GetAllBannersAdminQuery.cs
│   ├── BannerCacheKeys.cs
│   └── BannerMappingConfig.cs
BookLand.API/
├── Endpoints/BannerEndpoints.cs (Includes /admin, /paged/admin endpoints)
BookLand.BlazorApp/
├── Models/Banners/
├── Pages/Admin/Banners/
├── Services/Repositories/IBannerRepository.cs
└── Services/Repositories/BannerRepository.cs
```

**Structure Decision**: BookLand solution-standard minimal API backend + Blazor frontend.

## Complexity Tracking

| Violation | Why Needed | Simpler Alternative Rejected Because |
| --------- | ---------- | ------------------------------------ |
| None      | N/A        | N/A                                  |
