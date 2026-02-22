# Quickstart: Banner Management

## Local Setup

The Banner feature consists of typical full-stack artifacts across the BookLand workspace, specifically extending from standard MediatR Commands/Queries, Entity Framework Core DbContext schemas, Minimal APIs, and Blazor Web App admin dashboards.

### Steps to Run

1. **Verify Backend Pattern**: Ensure you reviewed the `SkillFile.md` and `backend_implementation_pattern.txt` to align strictly with the solution's Domain, Application, and Infrastructure boundaries.
2. **Apply Database Migration**: After generating the Initial DbConfiguration for the `Banner` model, run EF Core tools from the Package Manager Console or CLI to add a database migration and update your development database.
3. **Run Solution**: Press `F5` in your editor or run `dotnet run` for both `BookLand.API` and `BookLand.BlazorApp`.
4. **Test Banner Feature**:
   - Sign in to the Admin Dashboard (assuming authentication exists) via the Blazor interface.
   - Navigate to the newly mapped "Banners" route.
   - Test client and server-side image upload boundaries.

## Architecture Guidelines for Feature

- **CQRS Separation**: All updates must be triggered via command handlers (e.g., `CreateBannerCommand`). Validation rules defined in FluentValidation handle `IFormFile` validation.
- **Cache Integrity**: Write operations within `BookLand.Application` must clear the cache using `BannerCacheKeys.All`.
- **Testing Guidelines**: Execute local checks on image uploads exceeding 2MB and format boundary mismatch tests directly via the Frontend and API swagger documents.
