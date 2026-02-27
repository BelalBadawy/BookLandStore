<!--
SYNC IMPACT REPORT
Version change: 1.0.0 -> 1.1.0
Modified principles:
- Added: Strict Architectural Boundaries
- Added: CQRS Implementation
- Added: Backend Implementation Pattern First
- Added: Comprehensive Audit and Soft Deletes
- Added: Consistency and Caching
Added sections: Governance, Technical Standards
Removed sections: Default Template placeholders
Templates requiring updates:
✅ .specify/templates/plan-template.md
✅ .specify/templates/spec-template.md
✅ .specify/templates/tasks-template.md
-->

# BookLandStore Solution Constitution

## Core Principles

### I. Strict Architectural Boundaries

Enforce Clean Architecture strictly across Domain, Application, Infrastructure, API, and Blazor layers. Business logic MUST reside within Application Mediator handlers, not within API endpoints or UI components. Cross-layer dependencies must strictly point inward toward the Domain.

### II. CQRS Implementation

Read operations (Queries) and write operations (Commands) MUST be separated via the Mediator pattern. All write operations MUST implement the `IValidateMe` marker interface and be accompanied by corresponding FluentValidation rules (including Delete commands when operating in canonical mode).

### III. Backend Implementation Pattern First

Development MUST strictly adhere to the patterns defined in `SkillFile.md`. Do not introduce new libraries, architectural deviations, or "improvements" unless explicitly ratified. Ensure all required Phase 1-5 artifacts are generated for new entities.

### IV. Comprehensive Audit and Soft Deletes

Entities participating in core business logic MUST implement `IFullEntity` (or equivalent Auditable/SoftDelete interfaces). Records are to be soft-deleted by the DbContext rather than hard-deleted. Changes must be tracked with auditable fields (CreatedBy, CreatedAt, etc.) and RowVersion for optimistic concurrency.

### V. Consistency and Caching

Write operations MUST invalidate relevant cache keys (e.g., `[Feature]CacheKeys.All`) to maintain data consistency. Read operations, specifically paged queries, MUST consistently implement filtering (via `PagedFilterRequest`), switch-expression sorting, and pagination properly.

## Technical Standards

- **Language/Framework**: C# / .NET 10
- **Database**: SQL Server via Entity Framework Core
- **API**: Minimal APIs with versioning (`api/v{version:apiVersion}/...`)
- **Frontend**: Blazor Web App (WASM)

## Governance

- All pull requests and feature implementations MUST compile with the `backend_implementation_pattern.txt` checklist for the BookLandStore solution.
- Changes to these core principles or the foundational blueprints require a structured amendment and team consensus.
- Updates to this document require incrementing the `CONSTITUTION_VERSION`.

**Version**: 1.1.0 | **Ratified**: 2026-02-22 | **Last Amended**: 2026-02-22
