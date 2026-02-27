---
name: aspnetcore-infrastructure-layer
description: >
  Reference guide covering the EF Core DbContext, entity configurations, Identity
  setup, permission system, service implementations, background services, outbox
  processor, audit trail, data seeding, and middleware for the Infrastructure layer
  of any ASP.NET Core (.NET 10+) Clean Architecture project.
  Use this skill whenever creating new entity configurations, wiring new services,
  extending permissions, adding background workers, or scaffolding the persistence
  layer. Trigger this skill for any request involving the words "infrastructure layer",
  "DbContext", "entity configuration", "IEntityTypeConfiguration", "EF Core migration",
  "Identity", "JWT", "permission", "outbox", "audit trail", "background service",
  "seeder", "soft-delete filter", "cache service", or "middleware" — even if the user
  doesn't explicitly ask for a skill. Always use this skill before writing any
  infrastructure-layer class so conventions are applied from the very first line of code.
---

# ASP.NET Core — Infrastructure Layer Skill

## 1. Project Overview

`{Project}.Infrastructure` is the **persistence and cross-cutting-concerns** layer targeting **.NET 10+**.
It implements every interface defined in `{Project}.Application.Interfaces.Common` and owns:

- **SQL Server** via EF Core 10 (`Microsoft.EntityFrameworkCore.SqlServer`)
- **ASP.NET Core Identity** with custom user/role models (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`)
- **JWT Bearer** authentication (`Microsoft.AspNetCore.Authentication.JwtBearer`)
- **FluentEmail** SMTP sender (`FluentEmail.Core`, `FluentEmail.Smtp`)
- Background services, middleware, and distributed caching

Substitute `{Project}` with your actual solution name throughout (e.g., `MyApp`).

```
{Project}.Infrastructure/
├── {Project}.Infrastructure.csproj
├── GlobalUsings.cs
├── ServiceCollectionExtensions.cs
├── Extensions/
│   └── QueryExtensions.cs              ← soft-delete global filter helper
├── Identity/
│   ├── Attributes/
│   │   └── MustHavePermissionAttribute.cs
│   ├── Constants/
│   │   ├── AppAction.cs                ← CRUD action constants
│   │   ├── AppClaim.cs                 ← claim-type constant
│   │   ├── AppCredentials.cs           ← seed admin credentials
│   │   ├── AppFeature.cs               ← feature-name constants
│   │   ├── AppPermission.cs            ← permission registry
│   │   ├── AppRoles.cs                 ← role constants
│   │   └── AppService.cs              ← service-group constants
│   ├── CurrentUserMiddleware.cs
│   ├── IdentityServiceExtensions.cs    ← Identity + JWT pipeline
│   ├── Models/
│   │   ├── ApplicationRole.cs
│   │   ├── ApplicationRoleClaim.cs
│   │   ├── ApplicationUser.cs
│   │   ├── ApplicationUserClaim.cs
│   │   ├── ApplicationUserLogin.cs
│   │   ├── ApplicationUserRole.cs
│   │   └── ApplicationUserToken.cs
│   ├── Permissions/
│   │   ├── PermissionAuthorizationHandler.cs
│   │   ├── PermissionPolicyProvider.cs
│   │   └── PermissionRequirement.cs
│   └── Seeds/
│       └── IdentityDbSeeder.cs
├── Migrations/                          ← EF Core generated — do not edit manually
├── Persistence/
│   ├── Audit/
│   │   └── AuditEntry.cs
│   ├── Constants/
│   │   └── SchemaNames.cs
│   ├── Contexts/
│   │   └── ApplicationDbContext.cs
│   ├── DbConfigurations/
│   │   ├── AuditTrailConfiguration.cs
│   │   ├── IdentityConfiguration.cs    ← all Identity table configs
│   │   ├── LogUserActivityConfiguration.cs
│   │   ├── OutboxMessageConfiguration.cs
│   │   └── (one config file per domain entity)
│   ├── Interceptors/                    ← reserved for EF Core interceptors
│   └── Seeds/
│       ├── ApplicationDbSeeder.cs      ← orchestrates all seeders
│       └── FeaturesDbSeeder.cs         ← domain data seeds
└── Services/
    ├── Common/
    │   ├── DateTimeService.cs
    │   ├── DistributedCacheService.cs
    │   ├── InMemorySessionWrapper.cs
    │   └── MailSenderService.cs
    ├── LocalFileStorageService.cs
    ├── Logging/
    │   ├── LogUserActivityQueue.cs
    │   ├── LogUserActivityBackgroundService.cs
    │   └── UserActivityLoggingMiddleware.cs
    └── Outbox/
        └── OutboxPublisherBackgroundService.cs
```

---

## 2. Global Usings

Declared **once** in `GlobalUsings.cs`. Never repeat in individual files:

```csharp
global using {Project}.Domain.Entities;
global using {Project}.Domain.Interfaces;
global using {Project}.Infrastructure.Persistence.Contexts;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.EntityFrameworkCore.Metadata;
global using Microsoft.EntityFrameworkCore.Metadata.Builders;
global using Microsoft.Extensions.Configuration;
global using System.ComponentModel.DataAnnotations;
global using System.Data;
global using System.Linq.Expressions;
global using System.Reflection;
global using {Project}.Application.Interfaces.Common;
global using {Project}.Application.Enums;
```

---

## 3. Service Registration (`ServiceCollectionExtensions`)

### 3.1 `AddInfrastructureServices(IServiceCollection, IConfiguration)`

Called once from the host project. Chains:

| Private method / line                                     | What it registers                                                                                                        |
| --------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------ |
| `AddDatabase()`                                           | `ApplicationDbContext` (SqlServer), `ApplicationDbSeeder`, `FeaturesDbSeeder`, `IApplicationDbContext`                   |
| `AddIdentityServices()`                                   | ASP.NET Identity, `UserManager`, `RoleManager`, all identity services                                                    |
| `AddPermissions()`                                        | `IAuthorizationPolicyProvider` → `PermissionPolicyProvider`, `IAuthorizationHandler` → `PermissionAuthorizationHandler`  |
| `AddJwtAuthentication()`                                  | JWT Bearer scheme with signing-key validation                                                                            |
| `Configure<EmailConfiguration>`                           | Binds `appsettings.json → EmailConfiguration`                                                                            |
| `Configure<CacheConfiguration>`                           | Binds `appsettings.json → CacheConfiguration`                                                                            |
| `AddMemoryCache()`                                        | In-process memory cache                                                                                                  |
| `AddDistributedMemoryCache()`                             | Backing store for `IDistributedCache` (used by `DistributedCacheService`)                                                |
| `AddScoped<IEmailService, MailSenderService>`             | SMTP email service                                                                                                       |
| `AddScoped<IFileStorageService, LocalFileStorageService>` | Local wwwroot file storage                                                                                               |
| `AddScoped<IDateTimeService, DateTimeService>`            | UTC clock                                                                                                                |
| `AddScoped<ISessionWrapper, InMemorySessionWrapper>`      | Session abstraction                                                                                                      |
| `AddScoped<ICacheService, DistributedCacheService>`       | Cache abstraction                                                                                                        |
| `AddUserActivityLogging()`                                | `ILogUserActivityQueue` (Singleton) + `LogUserActivityBackgroundService` (Hosted)                                        |
| `AddOutboxProcessing()`                                   | `OutboxPublisherBackgroundService` (Hosted)                                                                              |

### 3.2 `UseInfrastructureAsync(IApplicationBuilder)` — Middleware Pipeline

```csharp
await seeder.SeedApplicationDatabaseAsync(); // runs migrations + seeds on startup

app.UseAuthentication()
   .UseCurrentUser()       // populates ICurrentUserService from HttpContext.User
   .UseAuthorization();
```

> **Rule:** Always call `UseAuthentication()` → `UseCurrentUser()` → `UseAuthorization()`
> in that exact order. `UseCurrentUser()` must run after JWT middleware has parsed the token.

### 3.3 Database Connection

```json
// appsettings.json
"ConnectionStrings": {
  "DefaultConnection": "Server=...;Database={ProjectDb};Trusted_Connection=True;..."
}
```

EF Core is configured with:
- SQL Server provider
- Migration history table: `"Migrations"` in schema `"EFCore"`
- Retry on failure: max 3 retries, 100 ms delay

---

## 4. ApplicationDbContext

**Inherits:** `IdentityDbContext<ApplicationUser, ApplicationRole, int, ApplicationUserClaim, ApplicationUserRole, ApplicationUserLogin, ApplicationRoleClaim, ApplicationUserToken>`  
**Implements:** `IApplicationDbContext`

### 4.1 Constructor Dependencies

| Dependency            | Purpose                                              |
| --------------------- | ---------------------------------------------------- |
| `IConfiguration`      | Read `EnableAuditLog` setting                        |
| `ICurrentUserService` | Populate `CreatedBy`, `LastModifiedBy`, `DeletedBy`  |
| `IDateTimeService`    | Populate `CreatedAt`, `LastModifiedAt`, `DeletedAt`  |

### 4.2 DbSet Properties

Defined with expression-body (`=> Set<T>()`) — not backing fields:

```csharp
// Infrastructure entities (always present)
public DbSet<AuditTrail>      AuditTrails       => Set<AuditTrail>();
public DbSet<OutboxMessage>   OutboxMessages    => Set<OutboxMessage>();

// Add one line per domain entity:
// public DbSet<MyEntity> MyEntities => Set<MyEntity>();
```

> **Rule:** When you add a new domain entity, add a `DbSet<T>` expression here
> AND add the corresponding property to `IApplicationDbContext`.

### 4.3 `SaveChangesAsync` — Automatic Field Population

On every save, the override:

1. **Audit fields** — sets `CreatedAt`/`CreatedBy` (Added) and `LastModifiedAt`/`LastModifiedBy` (Added + Modified)
2. **Soft-delete intercept** — if `EntityState.Deleted` and entity implements `ISoftDelete`, converts to `Modified`, sets `SoftDeleted = true`, `DeletedAt`, `DeletedBy`
3. **Audit log** — if `appsettings.json → EnableAuditLog = true`, calls `OnBeforeSaveChanges` / `OnAfterSaveChanges` to write `AuditTrail` records

### 4.4 `OnModelCreating`

```csharp
// 1. Let Identity configure its default tables
base.OnModelCreating(modelBuilder);

// 2. Apply all IEntityTypeConfiguration<T> classes in this assembly
modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

// 3. Global decimal precision: 18,6 on all decimal/decimal? properties
// 4. Global soft-delete query filter on all ISoftDelete entities
entityType.AddSoftDeleteQueryFilter(); // from QueryExtensions
```

### 4.5 Transaction API

```csharp
await context.StartTransaction(ct);
// ... multiple SaveChangesAsync calls ...
await context.CommitTransaction(ct);
// on failure:
await context.RollbackTransaction(ct);
```

> The context holds a single `IDbContextTransaction?` field. Calling `StartTransaction`
> when one is already active throws `InvalidOperationException`.

### 4.6 Outbox Helper

```csharp
context.AddOutboxMessage(new {FeatureName}CreatedEvent(entity.Id));
```

Serializes the notification with `Assembly.QualifiedName` as `Type` and camelCase JSON
as `Payload`, then adds to `OutboxMessages` (must be followed by `SaveChangesAsync`).

---

## 5. Entity Configurations (`DbConfigurations/`)

All configurations implement `IEntityTypeConfiguration<T>` and are discovered
automatically by `ApplyConfigurationsFromAssembly`.

### 5.1 Standard Business Entity Template

```csharp
namespace {Project}.Infrastructure.Persistence.DbConfigurations
{
    public class {MyEntity}Configuration : IEntityTypeConfiguration<{MyEntity}>
    {
        public void Configure(EntityTypeBuilder<{MyEntity}> builder)
        {
            builder.ToTable("{MyEntities}");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedOnAdd();

            // String properties: match [StringLength] from the domain entity
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            // Optional strings — do NOT add .IsRequired()
            builder.Property(x => x.Description)
                .HasMaxLength(500);

            // Enum stored as int
            builder.Property(x => x.Status)
                .IsRequired()
                .HasConversion<int>();

            // bool with explicit DB default
            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            // ISoftDelete members
            builder.Property(x => x.SoftDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // IDataConcurrency
            builder.Property(x => x.RowVersion)
                .IsRowVersion();
        }
    }
}
```

### 5.2 Self-Referential / Hierarchical Relationships

```csharp
builder.HasOne(x => x.Parent)
    .WithMany(x => x.Children)
    .HasForeignKey(x => x.ParentId)
    .OnDelete(DeleteBehavior.NoAction); // ALWAYS NoAction to prevent cascade loops
```

### 5.3 Computed Columns (Shadow Properties for Unique Constraints)

Use when you need a normalized unique index without polluting the domain entity:

```csharp
// Shadow property (not on the entity class)
builder.Property<string>("NormalizedName")
    .HasMaxLength(100)
    .HasComputedColumnSql("UPPER(LTRIM(RTRIM([Name])))", stored: true);

// Unique filtered index (excludes soft-deleted rows)
builder.HasIndex("NormalizedName")
    .IsUnique()
    .HasFilter("[SoftDeleted] = 0")
    .HasDatabaseName("UX_{MyEntities}_NormalizedName");
```

### 5.4 Database Schema Separation

Identity tables live in the `Identity` schema (`SchemaNames.Identity`):

```csharp
builder.ToTable("Users", SchemaNames.Identity);  // → Identity.Users
builder.ToTable("Roles", SchemaNames.Identity);  // → Identity.Roles
```

Domain entities use the **default schema** (`dbo`) — no explicit schema needed.

### 5.5 Outbox Index (always add)

```csharp
builder.HasIndex(x => new { x.ProcessedOnUtc, x.NextRetryOnUtc })
    .HasDatabaseName("IX_OutboxMessages_Dispatch");
```

---

## 6. Global Soft-Delete Query Filter (`QueryExtensions`)

Applied automatically in `OnModelCreating` to every entity implementing `ISoftDelete`:

```csharp
entityType.AddSoftDeleteQueryFilter();
// Generates: WHERE SoftDeleted = false
```

> **Consequence:** Handlers never need `.Where(x => !x.SoftDeleted)` — it is automatic.
> Use `.IgnoreQueryFilters()` only for admin or soft-delete restore scenarios.

---

## 7. Identity System

### 7.1 Identity Models

| Class                                    | Base                      | Extra Properties                                                                 |
| ---------------------------------------- | ------------------------- | -------------------------------------------------------------------------------- |
| `ApplicationUser`                        | `IdentityUser<int>`       | `FullName`, `CreatedDate`, `RefreshToken`, `RefreshTokenExpiryDate`, `IsActive`  |
| `ApplicationRole`                        | `IdentityRole<int>`       | `Description`                                                                    |
| `ApplicationRoleClaim`                   | `IdentityRoleClaim<int>`  | `Description`                                                                    |
| `ApplicationUserClaim/Login/Role/Token`  | Respective Identity base  | No extensions                                                                    |

All identity entities use **`int`** as the key type.

### 7.2 Roles

Defined in `AppRoles`:

```csharp
AppRoles.Admin   // "Admin"
AppRoles.Basic   // "Basic"
AppRoles.DefaultRoles  // IReadOnlyList<string> [ "Basic", "Admin" ]
```

### 7.3 Permission System

#### Permission Name Format

```
Permission.<Service>.<Feature>.<Action>
// Example: Permission.Identity.Users.Create
//          Permission.App.Products.Delete
```

#### Constant Classes

| Class        | Content                                                                    |
| ------------ | -------------------------------------------------------------------------- |
| `AppService` | Service group names (e.g., `Identity`, `App`) — add project-specific ones  |
| `AppFeature` | Feature names (e.g., `Users`, `Roles`) — one constant per domain feature   |
| `AppAction`  | `Create`, `Read`, `Update`, `Delete`                                       |
| `AppClaim`   | Claim-type constant used to store permissions in role claims               |

#### Defining a Permission Entry

```csharp
// Inside AppPermissions._all array — add 4 entries per feature:
new (AppService.App, AppFeature.{FeatureName}, AppAction.Create,  "Create {FeatureName}"),
new (AppService.App, AppFeature.{FeatureName}, AppAction.Read,    "Read {FeatureName}"),
new (AppService.App, AppFeature.{FeatureName}, AppAction.Update,  "Update {FeatureName}"),
new (AppService.App, AppFeature.{FeatureName}, AppAction.Delete,  "Delete {FeatureName}"),
```

The 5th constructor argument `IsBasic = true` marks a permission as available to
the `Basic` role (seeded automatically). Default is `false` (Admin only).

#### Using Permissions on Controllers / Actions

```csharp
[MustHavePermission(AppService.App, AppFeature.{FeatureName}, AppAction.Create)]
public async Task<IActionResult> Create{FeatureName}(...) { ... }
```

`MustHavePermissionAttribute` extends `AuthorizeAttribute` and sets the
`Policy` property to `AppPermission.NameFor(service, feature, action)`.

#### How Policy Resolution Works

1. `PermissionPolicyProvider` catches any policy name starting with `"Permission."`
   and creates a `PermissionRequirement` on the fly
2. `PermissionAuthorizationHandler` reads the user's role claims
   (`ClaimType = AppClaim.Permission`) and checks if the required permission value
   is present (supports `PermissionOperator.Any` / `PermissionOperator.All`)

### 7.4 `CurrentUserMiddleware`

```csharp
// Registered as: app.UseCurrentUser()
public class CurrentUserMiddleware(ICurrentUserService currentUserService) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        currentUserService.SetCurrentUser(context.User); // populate from JWT claims
        await next(context);
    }
}
```

Must run **after** `UseAuthentication()` so `context.User` is already populated.

---

## 8. Service Implementations

### 8.1 `DateTimeService`

```csharp
public class DateTimeService : IDateTimeService
{
    public DateTime NowUtc => DateTime.UtcNow;
}
```

Registered as `Scoped`. Never inject `DateTime.UtcNow` directly — always use this service.

### 8.2 `DistributedCacheService` (`ICacheService`)

- Backed by `IDistributedCache` (currently `AddDistributedMemoryCache`)
- Serializes/deserializes with `System.Text.Json` (camelCase, ignores nulls, ignores cycles)
- Sliding expiration driven by `CacheConfiguration.SlidingExpirationInMinutes`
- `Remove(key)` calls `IDistributedCache.Remove` directly — **no prefix matching**

```json
"CacheConfiguration": {
  "AbsoluteExpirationInHours": 1,
  "SlidingExpirationInMinutes": 30
}
```

### 8.3 `LocalFileStorageService` (`IFileStorageService`)

- Saves files to `wwwroot/<folderName>/<Guid><extension>`
- Returns just the **filename** (not the full path)
- Falls back to `Directory.GetCurrentDirectory()/wwwroot` if `WebRootPath` is empty
- Creates the target directory if it does not exist

```csharp
var fileName = await fileStorageService.SaveFileAsync(formFile, "images/{feature}");
// returns: "3f4a8b12-....jpg"
// saved at: wwwroot/images/{feature}/3f4a8b12-....jpg

fileStorageService.DeleteFile(fileName, "images/{feature}");
```

### 8.4 `MailSenderService` (`IEmailService`)

Uses `FluentEmail.Smtp`. Configuration bound from `appsettings.json → EmailConfiguration`.

```json
"EmailConfiguration": {
  "SmtpHost": "smtp.example.com",
  "SmtpPort": 587,
  "SmtpUser": "...",
  "SmtpPassword": "...",
  "FromEmail": "noreply@example.com",
  "FromName": "{ProjectName}"
}
```

### 8.5 `InMemorySessionWrapper` (`ISessionWrapper`)

Simple typed session helper using `IHttpContextAccessor`.
Serializes values as JSON to `ISession`.

---

## 9. Background Services

### 9.1 Outbox Publisher (`OutboxPublisherBackgroundService`)

Polls `OutboxMessages` every **5 seconds** (when idle), processes in batches of **50**.

**Dispatch algorithm:**

1. Query unprocessed messages (`ProcessedOnUtc IS NULL`) where `NextRetryOnUtc <= NOW` (or null)
2. Order by `Id` ASC
3. For each message: resolve `Type` → deserialize `Payload` → `mediator.Publish<TNotification>()`
4. On success: set `ProcessedOnUtc = now`, clear `NextRetryOnUtc` and `Error`
5. On failure: increment `RetryCount`, set `NextRetryOnUtc = now + exponential backoff`, store error

**Retry schedule:** `min(2^retryCount, 300)` seconds — capped at 5 minutes.

> **Rule:** All `INotification` types written to the outbox must be resolvable by
> `Type.GetType(assemblyQualifiedName)` — ensure they live in the application assembly.

### 9.2 User Activity Logger

**Three components:**

| Component                        | Role                                                                              |
| -------------------------------- | --------------------------------------------------------------------------------- |
| `UserActivityLoggingMiddleware`  | Captures every HTTP request (after response), builds `LogUserActivity`, enqueues  |
| `ILogUserActivityQueue` / `LogUserActivityQueue` | `Channel<LogUserActivity>` singleton — bounded capacity 1000      |
| `LogUserActivityBackgroundService` | Drains the channel, persists to DB in a new `IServiceScope`                     |

**Excluded paths** (middleware skips these):
`/health`, `/openapi`, `/scalar`, `/_blazor`, `/css`, `/js`, `/images`, `/lib`, `/favicon`  
Also skips `GET` requests to paths containing `.` (static files).

**Field truncation limits:**

| Field       | Max chars |
| ----------- | --------- |
| `IPAddress` | 50        |
| `Browser`   | 500       |
| `UserData`  | 4000      |

---

## 10. Audit Trail

Enabled via `appsettings.json`:

```json
"EnableAuditLog": true
```

When enabled, `SaveChangesAsync` calls:

1. `OnBeforeSaveChanges()` — snapshots all Changed/Added/Deleted entries into `AuditEntry` objects; adds non-temporary entries to `AuditTrails` immediately
2. `base.SaveChangesAsync()` — flushes changes (including `AuditTrail` records)
3. `OnAfterSaveChanges(auditEntries)` — resolves temporary PKs (auto-generated IDs) into pending entries, then saves them

`AuditEntry.ToAudit()` produces an `AuditTrail` with:
- `OldValues` / `NewValues` as JSON dictionaries
- `PrimaryKey` as JSON (handles composite keys)
- `AffectedColumns` as JSON array of changed property names

> `AuditTrail` entities themselves are excluded from audit (`if (entry.Entity is AuditTrail) continue`).

---

## 11. Data Seeding

### 11.1 Seeding Flow (runs on every startup)

```
ApplicationDbSeeder.SeedApplicationDatabaseAsync()
  ├── CheckAndApplyPendingMigrationAsync()     ← auto-migrates DB
  ├── IdentityDbSeeder.SeedIdentityDatabaseAsync()
  │     ├── SeedRolesAsync()                  ← creates Basic + Admin roles
  │     ├── AssignPermissionsToRoleAsync()    ← seeds role claims from AppPermissions
  │     ├── SeedAdminUserAsync()              ← creates admin user, assigns all roles
  │     └── SeedBasicUserAsync()              ← creates basic user, assigns Basic role
  └── FeaturesDbSeeder.SeedFeaturesDatabaseAsync()
        └── ← project-specific domain data
```

### 11.2 Adding Seeds for a New Feature

Open `FeaturesDbSeeder.cs` and add an idempotent check:

```csharp
if (!await _context.{MyEntities}.AnyAsync())
{
    await _context.{MyEntities}.AddRangeAsync(new[]
    {
        new {MyEntity} { Name = "Seed 1", IsActive = true, SortOrder = 1 }
    });
    await _context.SaveChangesAsync();
}
```

### 11.3 Default Credentials

Defined in `Identity/Constants/AppCredentials.cs` — contains the hardcoded
admin email and password used by `IdentityDbSeeder`. **Change before going to production.**

---

## 12. Adding a New Entity — Infrastructure Checklist

When a new domain entity is added:

```
[ ] IApplicationDbContext       — add DbSet<{MyEntity}> {MyEntities} { get; }
[ ] ApplicationDbContext        — add public DbSet<{MyEntity}> {MyEntities} => Set<{MyEntity}>();
[ ] DbConfigurations/           — create {MyEntity}Configuration.cs (see §5.1 template)
      [ ] ToTable("{MyEntities}")
      [ ] All property constraints matching domain annotations
      [ ] SoftDeleted HasDefaultValue(false) (global filter already applied)
      [ ] IsRowVersion() for RowVersion
      [ ] All relationships with explicit OnDelete behavior
[ ] EF Core migration           — Add-Migration Add{MyEntity}
      (seeder auto-applies migrations at startup)
[ ] FeaturesDbSeeder            — add idempotent seed data if required
[ ] Permissions (if CRUD is protected):
      [ ] AppFeature.cs         — add feature-name constant
      [ ] AppPermissions._all   — add 4 CRUD entries
      [ ] API endpoints         — decorate with [MustHavePermission(...)]
```

---

## 13. Adding a New Permission

1. **`AppFeature.cs`** — add `public const string {FeatureName} = nameof({FeatureName});`
2. **`AppPermissions._all`** — add CRUD entries:
   ```csharp
   new (AppService.App, AppFeature.{FeatureName}, AppAction.Create, "Create {FeatureName}"),
   new (AppService.App, AppFeature.{FeatureName}, AppAction.Read,   "Read {FeatureName}"),
   new (AppService.App, AppFeature.{FeatureName}, AppAction.Update, "Update {FeatureName}"),
   new (AppService.App, AppFeature.{FeatureName}, AppAction.Delete, "Delete {FeatureName}"),
   ```
3. **Usage on endpoint:**
   ```csharp
   [MustHavePermission(AppService.App, AppFeature.{FeatureName}, AppAction.Create)]
   ```

> The seeder re-assigns permissions to roles on every startup — new entries in `_all`
> are automatically granted to the `Admin` role the next time the application starts.

---

## 14. Namespace Conventions

| Folder                               | Namespace                                                 |
| ------------------------------------ | --------------------------------------------------------- |
| `Persistence/Contexts/`              | `{Project}.Infrastructure.Persistence.Contexts`           |
| `Persistence/DbConfigurations/`      | `{Project}.Infrastructure.Persistence.DbConfigurations`   |
| `Persistence/Audit/`                 | `{Project}.Infrastructure.Persistence.Audit`              |
| `Persistence/Constants/`             | `{Project}.Infrastructure.Persistence.Constants`          |
| `Persistence/Seeds/`                 | `{Project}.Infrastructure.Persistence.DbInitializers`     |
| `Identity/Models/`                   | `{Project}.Infrastructure.Identity.Models`                |
| `Identity/Constants/`                | `{Project}.Infrastructure.Identity.Constants`             |
| `Identity/Permissions/`              | `{Project}.Infrastructure.Identity.Permissions`           |
| `Identity/Attributes/`               | `{Project}.Infrastructure.Identity.Attributes`            |
| `Identity/Seeds/`                    | `{Project}.Infrastructure.Persistence.DbInitializers`     |
| `Services/Common/`                   | `{Project}.Infrastructure.Services.Common`                |
| `Services/Logging/`                  | `{Project}.Infrastructure.Services.Logging`               |
| `Services/Outbox/`                   | `{Project}.Infrastructure.Services.Outbox`                |
| `Extensions/`                        | `{Project}.Infrastructure.Extensions`                     |
| Root (`ServiceCollectionExtensions`) | `{Project}.Infrastructure`                                |

---

## 15. Key `appsettings.json` Configuration Keys

| Key                                                                                        | Type    | Effect                                                                               |
| ------------------------------------------------------------------------------------------ | ------- | ------------------------------------------------------------------------------------ |
| `ConnectionStrings:DefaultConnection`                                                      | string  | SQL Server connection string                                                         |
| `EnableAuditLog`                                                                           | bool    | Enables `AuditTrail` recording on every `SaveChangesAsync`                           |
| `CacheConfiguration:SlidingExpirationInMinutes`                                            | int     | Cache sliding window used by `DistributedCacheService`                               |
| `CacheConfiguration:AbsoluteExpirationInHours`                                             | int     | Absolute expiration ceiling                                                          |
| `EmailConfiguration:SmtpHost/Port/User/Password/FromEmail/FromName`                        | various | FluentEmail SMTP settings                                                            |
| `JwtConfiguration:Issuer/Audience/Secret/TokenExpiryInMinutes/RefreshTokenExpiryInDays`   | various | JWT token generation and validation                                                  |
