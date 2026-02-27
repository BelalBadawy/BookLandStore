---
name: BookLand Domain Layer Skill
description: >
  Reference guide covering all contracts, base classes, entities, enums,
  naming conventions, and structural rules for the BookLand.Domain project.
  Use this skill whenever creating, modifying, or reviewing domain entities,
  interfaces, or supporting types to ensure consistency with the established
  domain model.
---

# BookLand.Domain — Domain Layer Skill

## 1. Project Overview

`BookLand.Domain` is a **pure domain class library** targeting **.NET 10**.  
It has **zero external NuGet dependencies** — it references only the BCL and
`System.ComponentModel.DataAnnotations`/`Schema` (via global usings).

```
BookLand.Domain/
├── BookLand.Domain.csproj
├── GlobalUsings.cs
├── Common/
│   ├── BaseEntity.cs
│   └── DomainEvent.cs
├── Entities/
│   ├── AuditTrail.cs
│   ├── Banner.cs
│   ├── Category.cs
│   ├── LogUserActivity.cs
│   ├── Menu.cs
│   └── OutboxMessage.cs
├── Enums/
│   ├── BannerPageTarget.cs
│   └── BannerPosition.cs
└── Interfaces/
    ├── IAuditable.cs
    ├── IDataConcurrency.cs
    ├── IDomainEvent.cs
    ├── IEntity.cs
    ├── IFullEntity.cs
    ├── IMustHaveTenant.cs
    └── ISoftDelete.cs
```

---

## 2. Global Usings

Declared once in `GlobalUsings.cs`. Every domain file gets these implicitly:

```csharp
global using BookLand.Domain.Common;       // BaseEntity<TId>, DomainEvent
global using BookLand.Domain.Interfaces;   // All domain interfaces
global using System.ComponentModel.DataAnnotations;
global using System.ComponentModel.DataAnnotations.Schema;
```

> **Rule:** Never repeat these `using` statements inside individual `.cs` files.
> Only add explicit usings for namespaces NOT covered by the global list
> (e.g., `BookLand.Domain.Enums`).

---

## 3. Common Base Classes

### 3.1 `BaseEntity<TId>` — `Common/BaseEntity.cs`

```csharp
public abstract class BaseEntity<TId> : IEntity<TId> where TId : notnull
{
    [Key]
    public TId Id { get; set; }
}
```

| Rule               | Detail                                                                                           |
| ------------------ | ------------------------------------------------------------------------------------------------ |
| **Always inherit** | Every domain entity **must** inherit `BaseEntity<TId>`                                           |
| **Id type**        | Use `int` for standard entities; use `long` for high-volume/log entities (e.g., `OutboxMessage`) |
| **`[Key]`**        | Applied to `Id` on the base class — do NOT re-declare `[Key]` on subclasses                      |

### 3.2 `DomainEvent` — `Common/DomainEvent.cs`

```csharp
public abstract class DomainEvent
{
    protected DomainEvent()
    {
        DateOccurred = DateTimeOffset.UtcNow;
    }

    public bool IsPublished { get; set; }
    public DateTimeOffset DateOccurred { get; protected set; } = DateTime.UtcNow;
}
```

| Rule           | Detail                                                                      |
| -------------- | --------------------------------------------------------------------------- |
| **Purpose**    | Base class for all domain events raised by entities                         |
| **Naming**     | Domain event classes must end with `Event` (e.g., `BannerCreatedEvent`)     |
| **Timestamp**  | Always UTC via `DateTimeOffset.UtcNow` set in the constructor               |
| **Publishing** | `IsPublished` is flipped by the event dispatcher after the event is handled |

---

## 4. Interfaces

### 4.1 `IEntity` / `IEntity<TId>` — `Interfaces/IEntity.cs`

```csharp
// Marker interface — no members
public interface IEntity { }

// Typed contract — provides a strongly-typed Id
public interface IEntity<TId> : IEntity
{
    TId Id { get; protected set; }
}
```

### 4.2 `IAuditable` — `Interfaces/IAuditable.cs`

```csharp
public interface IAuditable
{
    int? CreatedBy   { get; set; }   // nullable — system-created records may have no user
    DateTime CreatedAt { get; set; } // [DataType(DataType.DateTime)]
    int? LastModifiedBy  { get; set; }
    DateTime? LastModifiedAt { get; set; } // [DataType(DataType.DateTime)]
}
```

Implementations are auto-populated by `ApplicationDbContext.SaveChangesAsync` via `ICurrentUserService` and `IDateTimeService`.

### 4.3 `ISoftDelete` — `Interfaces/ISoftDelete.cs`

```csharp
public interface ISoftDelete
{
    bool      SoftDeleted { get; set; }
    int?      DeletedBy   { get; set; }
    DateTime? DeletedAt   { get; set; } // [DataType(DataType.DateTime)]
}
```

> **Rule:** Entities implementing `ISoftDelete` are **never** hard-deleted from the database.
> The Infrastructure layer's `ApplicationDbContext` applies a global query filter
> `WHERE SoftDeleted = 0` so soft-deleted rows are invisible to all queries by default.

### 4.4 `IDataConcurrency` — `Interfaces/IDataConcurrency.cs`

```csharp
public interface IDataConcurrency
{
    [Timestamp]
    byte[] RowVersion { get; set; }
}
```

Provides optimistic concurrency control. EF Core maps `[Timestamp]` to a SQL Server `rowversion` column.

### 4.5 `IFullEntity` — `Interfaces/IFullEntity.cs`

```csharp
// Composite interface: auditable + soft-delete + optimistic concurrency
public interface IFullEntity : IAuditable, ISoftDelete, IDataConcurrency { }
```

> **Rule:** Any standard business entity (e.g., `Banner`, `Category`) **must** implement
> `IFullEntity`. Only use standalone interfaces for special-purpose or non-business entities
> (e.g., `AuditTrail`, `OutboxMessage`, `LogUserActivity`).

### 4.6 `IMustHaveTenant` — `Interfaces/IMustHaveTenant.cs`

```csharp
public interface IMustHaveTenant
{
    int TenantId { get; set; }
}
```

> Available for multi-tenant scenarios; currently no entity implements this.

### 4.7 `IDomainEvent` — `Interfaces/IDomainEvent.cs`

```csharp
// Marker interface for domain events (alternative path to DomainEvent base class)
public interface IDomainEvent { }
```

---

## 5. Entities

### 5.1 Standard Business Entity Template

All business entities follow this exact structure. Use this as the template
when creating a new entity:

```csharp
using BookLand.Domain.Enums; // only if the entity references an Enum

namespace BookLand.Domain.Entities
{
    public class MyEntity : BaseEntity<int>, IFullEntity
    {
        // ── Business Properties ──────────────────────────────────────
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // Use nullable string for optional text fields
        [StringLength(500)]
        public string? Description { get; set; }

        // Use bool with default = true for active-flag pattern
        public bool IsActive { get; set; } = true;

        // Use int for ordering/display priority
        public int SortOrder { get; set; }

        // ── Navigation Properties (if applicable) ────────────────────
        // public int? ParentId { get; set; }
        // public virtual MyEntity? Parent { get; set; }
        // public virtual ICollection<MyEntity> Children { get; set; } = new HashSet<MyEntity>();

        // ── IFullEntity implementation ────────────────────────────────
        // ISoftDelete
        public bool      SoftDeleted { get; set; }
        public int?      DeletedBy   { get; set; }
        public DateTime? DeletedAt   { get; set; }

        // IAuditable
        public int?      CreatedBy       { get; set; }
        public DateTime  CreatedAt       { get; set; }
        public int?      LastModifiedBy  { get; set; }
        public DateTime? LastModifiedAt  { get; set; }

        // IDataConcurrency
        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
```

### 5.2 Existing Entities Reference

#### `Banner : BaseEntity<int>, IFullEntity`

| Property                  | Type               | Constraint            | Notes                        |
| ------------------------- | ------------------ | --------------------- | ---------------------------- |
| `Title`                   | `string`           | `[StringLength(100)]` | Required                     |
| `ImagePath`               | `string`           | —                     | Path/URL to the banner image |
| `Subtitle`                | `string?`          | `[StringLength(150)]` | Optional                     |
| `Description`             | `string?`          | `[StringLength(500)]` | Optional                     |
| `Url`                     | `string`           | —                     | Click-through URL            |
| `DisplayOrder`            | `int`              | —                     | Ordering priority            |
| `Position`                | `BannerPosition`   | —                     | Enum                         |
| `PageTarget`              | `BannerPageTarget` | —                     | Enum                         |
| `StartDate`               | `DateTime?`        | —                     | Visibility window start      |
| `EndDate`                 | `DateTime?`        | —                     | Visibility window end        |
| `IsActive`                | `bool`             | default `true`        | Manual toggle                |
| _(+ IFullEntity members)_ |                    |                       |                              |

#### `Category : BaseEntity<int>, IFullEntity`

| Property                  | Type                    | Constraint            | Notes               |
| ------------------------- | ----------------------- | --------------------- | ------------------- |
| `Name`                    | `string`                | `[StringLength(100)]` | Required            |
| `Slug`                    | `string`                | `[StringLength(150)]` | URL-friendly slug   |
| `ParentId`                | `int?`                  | —                     | Self-referential FK |
| `Parent`                  | `Category?`             | virtual               | Navigation          |
| `Children`                | `ICollection<Category>` | `HashSet<>`           | Inverse navigation  |
| `IsActive`                | `bool`                  | default `true`        |                     |
| `SortOrder`               | `int`                   | —                     | Display order       |
| _(+ IFullEntity members)_ |                         |                       |                     |

#### `Menu : BaseEntity<int>` _(no IFullEntity)_

| Property    | Type      | Constraint            | Notes               |
| ----------- | --------- | --------------------- | ------------------- |
| `Title`     | `string`  | `[StringLength(50)]`  |                     |
| `Link`      | `string?` | `[StringLength(300)]` |                     |
| `Type`      | `string`  | `[StringLength(20)]`  | Rendering hint      |
| `ParentId`  | `int?`    | —                     | Self-referential FK |
| `Parent`    | `Menu?`   | virtual               | Navigation          |
| `SortOrder` | `int`     | —                     |                     |
| `IsActive`  | `bool`    | default `true`        |                     |

> `Menu` deliberately omits `IFullEntity` — menu items are admin-managed and
> do not require auditing or soft-delete.

#### `AuditTrail : BaseEntity<int>` _(no IFullEntity)_

| Property          | Type       | Notes                                    |
| ----------------- | ---------- | ---------------------------------------- |
| `UserId`          | `int?`     | Actor; nullable for system actions       |
| `Type`            | `string?`  | e.g., `"Create"`, `"Update"`, `"Delete"` |
| `TableName`       | `string?`  | Affected EF entity name                  |
| `DateTime`        | `DateTime` | When the change occurred                 |
| `OldValues`       | `string?`  | JSON snapshot before change              |
| `NewValues`       | `string?`  | JSON snapshot after change               |
| `AffectedColumns` | `string?`  | JSON array of changed property names     |
| `PrimaryKey`      | `string?`  | Affected row's primary key               |

> `AuditTrail` is an append-only log table. It does **not** implement `IFullEntity`.

#### `OutboxMessage : BaseEntity<long>` _(uses `long` Id)_

| Property         | Type        | Constraint                      | Notes                               |
| ---------------- | ----------- | ------------------------------- | ----------------------------------- |
| `Type`           | `string`    | `[Required][StringLength(512)]` | Fully-qualified event type name     |
| `Payload`        | `string`    | `[Required]`                    | Serialized event payload (JSON)     |
| `OccurredOnUtc`  | `DateTime`  | —                               | When the event was raised           |
| `ProcessedOnUtc` | `DateTime?` | —                               | When it was successfully dispatched |
| `RetryCount`     | `int`       | —                               | Number of attempted deliveries      |
| `NextRetryOnUtc` | `DateTime?` | —                               | Scheduled retry time                |
| `Error`          | `string?`   | `[StringLength(4000)]`          | Last error message                  |

> Uses `long` for the Id to support high-throughput message volumes.

#### `LogUserActivity` _(standalone — no BaseEntity, no IFullEntity)_

| Property         | Type       | Notes                                  |
| ---------------- | ---------- | -------------------------------------- |
| `Id`             | `int`      | Manual primary key                     |
| `UserId`         | `int`      | Required — who acted                   |
| `CreatedDate`    | `DateTime` | When the activity occurred             |
| `UrlData`        | `string`   | Accessed URL                           |
| `UserData`       | `string`   | Request data                           |
| `IPAddress`      | `string`   | Client IP                              |
| `Browser`        | `string`   | User-Agent                             |
| `HttpMethod`     | `string`   | `GET`, `POST`, etc.                    |
| `ImpersonatedBy` | `int?`     | Set when an admin acts as another user |

> `LogUserActivity` is a pure log entity. It does not use `BaseEntity<TId>` or
> `IFullEntity`. It uses file-scoped namespace syntax (the only entity that does).

---

## 6. Enums

All enums live in `BookLand.Domain.Enums`. They are **not** covered by global
usings — add an explicit `using BookLand.Domain.Enums;` in files that need them.

### `BannerPosition`

```csharp
public enum BannerPosition
{
    HomeTop       = 1,
    HomeMiddle    = 2,
    HomeBottom    = 3,
    Sidebar       = 4,
    CategoryTop   = 5
}
```

### `BannerPageTarget`

```csharp
public enum BannerPageTarget
{
    HomePage         = 1,
    AllCategories    = 2,
    SpecificCategory = 3,
    ProductDetail    = 4,
    AllPages         = 5
}
```

> **Convention:** Enum values always start at **1** (not 0) to distinguish
> "not set" from a valid value. Use explicit integer assignments.

---

## 7. Naming & Structural Conventions

| Concern                 | Convention                                                                  |
| ----------------------- | --------------------------------------------------------------------------- |
| **Namespace**           | `BookLand.Domain.<Folder>` — mirrors the folder structure                   |
| **Id type**             | `int` for business entities; `long` for high-volume/infrastructure entities |
| **String defaults**     | Non-nullable strings → `= string.Empty;`                                    |
| **Collection defaults** | `= new HashSet<T>();` for navigation collections                            |
| **RowVersion default**  | `= Array.Empty<byte>();`                                                    |
| **IsActive default**    | `= true`                                                                    |
| **Enum property**       | Declare the enum type directly (not `int`) on the entity                    |
| **Nullable strings**    | Use `string?` for optional text fields                                      |
| **`[StringLength]`**    | Always annotate string properties with a max-length                         |
| **`[Required]`**        | Use for non-nullable reference-type properties on infrastructure entities   |
| **Navigation props**    | Mark `virtual` to allow EF Core lazy loading proxy                          |
| **Self-referential**    | `ParentId` FK + `Parent` navigation + `Children` collection                 |
| **File-scoped ns**      | Only used in `LogUserActivity.cs`; prefer block-scoped `{}` for consistency |

---

## 8. IFullEntity Implementation Checklist

When creating a new business entity, verify that all `IFullEntity` members are
explicitly declared on the concrete class (not on a base class):

```
[ ] bool      SoftDeleted    { get; set; }
[ ] int?      DeletedBy      { get; set; }
[ ] DateTime? DeletedAt      { get; set; }
[ ] int?      CreatedBy      { get; set; }
[ ] DateTime  CreatedAt      { get; set; }
[ ] int?      LastModifiedBy { get; set; }
[ ] DateTime? LastModifiedAt { get; set; }
[ ] byte[]    RowVersion     { get; set; } = Array.Empty<byte>();
```

---

## 9. When to Use Each Interface

| Scenario                                                     | Interface / Base                              |
| ------------------------------------------------------------ | --------------------------------------------- |
| Standard business entity (Product, Order, Banner, Category…) | `BaseEntity<int>` + `IFullEntity`             |
| Entity needing only audit (no soft-delete)                   | `BaseEntity<int>` + `IAuditable`              |
| Entity needing only soft-delete                              | `BaseEntity<int>` + `ISoftDelete`             |
| Infrastructure / log entity (no full tracking)               | `BaseEntity<int>` only — or standalone        |
| High-volume / event store entity                             | `BaseEntity<long>` (no `IFullEntity`)         |
| Domain event class                                           | Extend `DomainEvent` abstract class           |
| Multi-tenant entity                                          | Add `IMustHaveTenant` alongside `IFullEntity` |

---

## 10. Adding a New Entity — Step-by-Step

1. **Create** `BookLand.Domain/Entities/MyEntity.cs`
2. **Namespace**: `BookLand.Domain.Entities`
3. **Inherit**: `BaseEntity<int>, IFullEntity` (for business entities)
4. **Declare** all `IFullEntity` members explicitly on the class
5. **Add** `[StringLength(n)]` to every `string` property
6. **Default** non-nullable strings to `= string.Empty;`
7. **Default** `RowVersion` to `= Array.Empty<byte>();`
8. **Default** `IsActive` to `= true` if the entity supports activation
9. **Add** explicit `using BookLand.Domain.Enums;` if enums are referenced
10. **Do NOT** add other using directives already covered by `GlobalUsings.cs`

---

## 11. Adding a New Enum

1. **Create** `BookLand.Domain/Enums/MyEnum.cs`
2. **Namespace**: `BookLand.Domain.Enums`
3. **Start values at 1** — not 0
4. **Use explicit integer assignments** for every member
5. Reference in entity with `using BookLand.Domain.Enums;` in that entity file
