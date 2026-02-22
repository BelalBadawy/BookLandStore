# Phase 0: Research (Banner Management)

## Image Upload and Storage Mechanism

- **Decision**: Store images directly on the API server's local file system (e.g., in a `wwwroot/images/banners` directory) and save the relative file path to the `Banner.ImagePath` property. Validate file size and type using standard ASP.NET Core `IFormFile` checks.
- **Rationale**: Minimal complexity. The BookLandStore likely serves static files from the API. Aligning with this approach avoids introducing external blob storage dependencies unless explicitly configured.
- **Alternatives considered**: Azure Blob Storage or AWS S3. Rejected to keep the implementation strictly within existing boundaries and avoid infrastructure changes not requested in the spec.

## Page Target and Position Enums

- **Decision**: Define Enum structures for `BannerPosition` (Top, Bottom, Left) and `BannerPageTarget` (HomePage, CategoryPage, ProductPage, AllPages) inside `BookLand.Domain.Enums` (or within the `Banner` class implicitly as an enum if preferred).
- **Rationale**: Enforce data integrity at the domain level.
- **Alternatives considered**: String constants. Enumerations are safer and map cleanly to DB INT columns in EF Core.
