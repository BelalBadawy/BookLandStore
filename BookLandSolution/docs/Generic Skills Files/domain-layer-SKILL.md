---
name: aspnetcore-domain-layer
description: >
  Reference guide and construction rulebook for the Domain layer of any ASP.NET Core (.NET 10+)
  Clean Architecture project. Use this skill whenever creating, modifying, reviewing, or
  scaffolding domain entities, interfaces, enums, base classes, or domain events to ensure
  consistency with the established domain model. Trigger this skill for any request involving
  the words "domain layer", "entity", "IFullEntity", "BaseEntity", "domain event", "soft delete",
  "audit trail", "outbox", or "clean architecture domain" — even if the user doesn't explicitly
  ask for a skill. Always use this skill before writing any domain class so conventions are applied
  from the very first line of code.
---

# ASP.NET Core — Domain Layer Skill

## 1. Project Overview

The Domain project is a **pure class library** targeting **.NET 10+**.  
It has **zero external NuGet dependencies** — it references only the BCL and
`System.ComponentModel.DataAnnotations` / `Schema` (via global usings).

Substitute `{Project}` with your actual project/solution name throughout (e.g., `MyApp`).

```
{Project}.Domain/
├── {Project}.Domain.csproj
├── GlobalUsings.cs
├── Common/
│   ├── BaseEntity.cs
│   └── DomainEvent.cs
├── Entities/
│   └── (your entities here)
├── Enums/
│   └── (your enums here)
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

Declared **once** in `GlobalUsings.cs`. Every domain file gets these implicitly:

```csharp
global using {Project}.Domain.Common;      // BaseEntity<TId>, DomainEvent
global using {Project}.Domain.Interfaces;  // All domain interfaces
global using System.ComponentModel.DataAnnotations;
global using System.ComponentModel.DataAnnotations.Schema;
```

> **Rule:** Never repeat these `using` statements inside individual `.cs` files.
> Only add explicit `using` directives for namespaces NOT covered above
> (e.g., `{Project}.Domain.Enums`).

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

| Rule               | Detail                                                                                               |
| ------------------ | ---------------------------------------------------------------------------------------------------- |
| **Always inherit** | Every domain entity **must** inherit `BaseEntity<TId>`                                               |
| **Id type**        | Use `int` for standard entities; use `long` for high-volume/log entities (e.g., `OutboxMessage`)     |
| **`[Key]`**        | Applied to `Id` on the base class — do **not** re-declare `[Key]` on subclasses                      |

### 3.2 `DomainEvent` — `Common/DomainEvent.cs`

```csharp
public abstract class DomainEvent
{
    protected DomainEvent()
    {
        DateOccurred = DateTimeOffset.UtcNow;
    }

    public bool IsPublished { get; set; }
    public DateTimeOffset DateOccurred { get; protected set; } = DateTimeOffset.UtcNow;
}
```

| Rule           | Detail                                                                       |
| -------------- | ---------------------------------------------------------------------------- |
| **Purpose**    | Base class for all domain events raised by entities                          |
| **Naming**     | Domain event classes must end with `Event` (e.g., `OrderCreatedEvent`)       |
| **Timestamp**  | Always UTC via `DateTimeOffset.UtcNow` set in the constructor                |
| **Publishing** | `IsPublished` is flipped by the event dispatcher after the event is handled  |

---

## 4. Interfaces

### 4.1 `IEntity` / `IEntity<TId>` — `Interfaces/IEntity.cs`

```csharp
public interface IEntity { }

public interface IEntity<TId> : IEntity
{
    TId Id { get; protected set; }
}
```

### 4.2 `IAuditable` — `Interfaces/IAuditable.cs`

```csharp
public interface IAuditable
{
    int?      CreatedBy       { get; set; }
    DateTime  CreatedAt       { get; set; }
    int?      LastModifiedBy  { get; set; }
    DateTime? LastModifiedAt  { get; set; }
}
```

> Auto-populated by `ApplicationDbContext.SaveChangesAsync` via `ICurrentUserService` and `IDateTimeService`.

### 4.3 `ISoftDelete` — `Interfaces/ISoftDelete.cs`

```csharp
public interface ISoftDelete
{
    bool      SoftDeleted { get; set; }
    int?      DeletedBy   { get; set; }
    DateTime? DeletedAt   { get; set; }
}
```

> Entities implementing `ISoftDelete` are **never** hard-deleted.
> `ApplicationDbContext` applies a global query filter `WHERE SoftDeleted = 0`.

### 4.4 `IDataConcurrency` — `Interfaces/IDataConcurrency.cs`

```csharp
public interface IDataConcurrency
{
    [Timestamp]
    byte[] RowVersion { get; set; }
}
```

> EF Core maps `[Timestamp]` to a SQL Server `rowversion` column for optimistic concurrency.

### 4.5 `IFullEntity` — `Interfaces/IFullEntity.cs`

```csharp
// Composite: auditable + soft-delete + optimistic concurrency
public interface IFullEntity : IAuditable, ISoftDelete, IDataConcurrency { }
```

> **Rule:** Any standard business entity **must** implement `IFullEntity`.
> Use standalone interfaces only for special-purpose entities (audit logs, outbox, activity logs).

### 4.6 `IMustHaveTenant` — `Interfaces/IMustHaveTenant.cs`

```csharp
public interface IMustHaveTenant
{
    int TenantId { get; set; }
}
```

> Add alongside `IFullEntity` for multi-tenant entities.

### 4.7 `IDomainEvent` — `Interfaces/IDomainEvent.cs`

```csharp
// Marker interface — alternative to inheriting DomainEvent base class
public interface IDomainEvent { }
```

---

## 5. Entity Templates

### 5.1 Standard Business Entity

Use this exact template for any new business entity:

```csharp
using {Project}.Domain.Enums; // only if the entity references an Enum

namespace {Project}.Domain.Entities
{
    public class MyEntity : BaseEntity<int>, IFullEntity
    {
        // ── Business Properties ──────────────────────────────────────
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public int SortOrder { get; set; }

        // ── Navigation Properties (if applicable) ────────────────────
        // public int? ParentId { get; set; }
        // public virtual MyEntity? Parent { get; set; }
        // public virtual ICollection<MyEntity> Children { get; set; } = new HashSet<MyEntity>();

        // ── IFullEntity Implementation ────────────────────────────────
        // ISoftDelete
        public bool      SoftDeleted    { get; set; }
        public int?      DeletedBy      { get; set; }
        public DateTime? DeletedAt      { get; set; }

        // IAuditable
        public int?      CreatedBy      { get; set; }
        public DateTime  CreatedAt      { get; set; }
        public int?      LastModifiedBy { get; set; }
        public DateTime? LastModifiedAt { get; set; }

        // IDataConcurrency
        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
```

### 5.2 Infrastructure / Log Entity (no `IFullEntity`)

For append-only or high-volume tables (audit logs, outbox messages, activity logs):

```csharp
namespace {Project}.Domain.Entities
{
    public class MyLogEntity : BaseEntity<long> // use long for high-volume
    {
        [Required]
        [StringLength(512)]
        public string Type { get; set; } = string.Empty;

        [Required]
        public string Payload { get; set; } = string.Empty;

        public DateTime OccurredOnUtc  { get; set; }
        public DateTime? ProcessedOnUtc { get; set; }
        public int RetryCount          { get; set; }
        public DateTime? NextRetryOnUtc { get; set; }

        [StringLength(4000)]
        public string? Error { get; set; }
    }
}
```

### 5.3 Built-In Infrastructure Entities (scaffold these in every project)

#### `AuditTrail : BaseEntity<int>`

| Property          | Type       | Notes                                    |
| ----------------- | ---------- | ---------------------------------------- |
| `UserId`          | `int?`     | Actor; nullable for system actions       |
| `Type`            | `string?`  | `"Create"`, `"Update"`, `"Delete"`       |
| `TableName`       | `string?`  | Affected EF entity name                  |
| `DateTime`        | `DateTime` | When the change occurred                 |
| `OldValues`       | `string?`  | JSON snapshot before change              |
| `NewValues`       | `string?`  | JSON snapshot after change               |
| `AffectedColumns` | `string?`  | JSON array of changed property names     |
| `PrimaryKey`      | `string?`  | Affected row's primary key               |

#### `OutboxMessage : BaseEntity<long>`

| Property         | Type        | Notes                               |
| ---------------- | ----------- | ----------------------------------- |
| `Type`           | `string`    | `[Required][StringLength(512)]`     |
| `Payload`        | `string`    | `[Required]` — serialized JSON      |
| `OccurredOnUtc`  | `DateTime`  | When the event was raised           |
| `ProcessedOnUtc` | `DateTime?` | When successfully dispatched        |
| `RetryCount`     | `int`       | Delivery attempts                   |
| `NextRetryOnUtc` | `DateTime?` | Scheduled retry time                |
| `Error`          | `string?`   | `[StringLength(4000)]`              |

---

## 6. Enums

All enums live in `{Project}.Domain.Enums`. They are **not** covered by global usings —
add an explicit `using {Project}.Domain.Enums;` in any file that references them.

```csharp
namespace {Project}.Domain.Enums
{
    public enum MyEnum
    {
        FirstValue  = 1,   // always start at 1
        SecondValue = 2,
        ThirdValue  = 3
    }
}
```

| Convention           | Rule                                                              |
| -------------------- | ----------------------------------------------------------------- |
| **Start at 1**       | Never use 0 — reserve it to mean "not set / uninitialized"        |
| **Explicit values**  | Always assign explicit integers to every member                   |
| **Namespace**        | `{Project}.Domain.Enums`                                          |
| **Reference**        | Declare as the enum type on entity properties (not `int`)         |

---

## 7. Naming & Structural Conventions

| Concern                | Convention                                                                      |
| ---------------------- | ------------------------------------------------------------------------------- |
| **Namespace**          | `{Project}.Domain.<Folder>` — mirrors folder structure                          |
| **Id type**            | `int` for business entities; `long` for high-volume / infrastructure entities   |
| **String defaults**    | Non-nullable strings → `= string.Empty;`                                        |
| **Collection defaults**| `= new HashSet<T>();` for navigation collections                                |
| **RowVersion default** | `= Array.Empty<byte>();`                                                        |
| **IsActive default**   | `= true`                                                                        |
| **Enum properties**    | Declare as the enum type (not `int`) on the entity                              |
| **Nullable strings**   | Use `string?` for optional text fields                                          |
| **`[StringLength]`**   | Always annotate every `string` property with a max-length                       |
| **`[Required]`**       | Use for non-nullable reference-type properties on infrastructure entities       |
| **Navigation props**   | Mark `virtual` to allow EF Core lazy-loading proxy                              |
| **Self-referential**   | `ParentId` FK + `Parent` navigation + `Children` collection                     |
| **File-scoped ns**     | Avoid unless a project-wide convention — prefer block-scoped `{}` for consistency |
| **Global usings**      | Never repeat usings already declared in `GlobalUsings.cs`                       |

---

## 8. IFullEntity Implementation Checklist

Before saving a new business entity, verify every member is **explicitly declared**
on the concrete class (not on a base class):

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

| Scenario                                           | Interface / Base                                  |
| -------------------------------------------------- | ------------------------------------------------- |
| Standard business entity                           | `BaseEntity<int>` + `IFullEntity`                 |
| Entity needing only audit (no soft-delete)         | `BaseEntity<int>` + `IAuditable`                  |
| Entity needing only soft-delete                    | `BaseEntity<int>` + `ISoftDelete`                 |
| Infrastructure / log entity (no full tracking)     | `BaseEntity<int>` only — or standalone            |
| High-volume / event-store entity                   | `BaseEntity<long>` (no `IFullEntity`)             |
| Domain event class                                 | Extend `DomainEvent` abstract class               |
| Multi-tenant entity                                | Add `IMustHaveTenant` alongside `IFullEntity`     |

---

## 10. Adding a New Entity — Step-by-Step

1. **Create** `{Project}.Domain/Entities/MyEntity.cs`
2. **Namespace**: `{Project}.Domain.Entities`
3. **Inherit**: `BaseEntity<int>, IFullEntity` (for business entities)
4. **Declare** all `IFullEntity` members explicitly on the class
5. **Add** `[StringLength(n)]` to every `string` property
6. **Default** non-nullable strings to `= string.Empty;`
7. **Default** `RowVersion` to `= Array.Empty<byte>();`
8. **Default** `IsActive` to `= true` if the entity supports activation
9. **Add** explicit `using {Project}.Domain.Enums;` if enums are referenced
10. **Do NOT** repeat using directives already covered by `GlobalUsings.cs`

---

## 11. Adding a New Enum — Step-by-Step

1. **Create** `{Project}.Domain/Enums/MyEnum.cs`
2. **Namespace**: `{Project}.Domain.Enums`
3. **Start values at 1** — not 0
4. **Use explicit integer assignments** for every member
5. Reference in entity with `using {Project}.Domain.Enums;` in that entity file

---

## 12. Adding a Domain Event — Step-by-Step

1. **Create** `{Project}.Domain/Events/MyEntityCreatedEvent.cs` (or inside the entity folder)
2. **Namespace**: `{Project}.Domain.Events`
3. **Inherit**: `DomainEvent`
4. **Name**: must end with `Event`
5. Carry only the data consumers need (entity Id, key snapshot fields)

```csharp
namespace {Project}.Domain.Events
{
    public class MyEntityCreatedEvent : DomainEvent
    {
        public MyEntityCreatedEvent(int entityId)
        {
            EntityId = entityId;
        }

        public int EntityId { get; }
    }
}
```
