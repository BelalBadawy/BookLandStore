# Data Model: Banner Management

## `Banner` Entity

Inherits from `BaseEntity<int>`, implements `IFullEntity`.

### Definition

```csharp
namespace BookLand.Domain.Entities
{
    public class Banner : BaseEntity<int>, IFullEntity
    {
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public string ImagePath { get; set; } = string.Empty;

        [StringLength(150)]
        public string? Subtitle { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public string Url { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        public BannerPosition Position { get; set; }

        public BannerPageTarget PageTarget { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; } = true;

        // IFullEntity (Auditable & SoftDelete) overrides
        public bool SoftDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedAt { get; set; }

        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? LastModifiedBy { get; set; }
        public DateTime? LastModifiedAt { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
```

### Enumerations

- `BannerPosition`: 1 = Top, 2 = Bottom, 3 = Left
- `BannerPageTarget`: 1 = HomePage, 2 = CategoryPage, 3 = ProductPage, 4 = AllPages

### Validation Rules (FluentValidation)

- `Title`: Required, Max 100 characters.
- `Url`: Required, must be a valid URL format.
- `DisplayOrder`: Required, >= 0.
- `StartDate` & `EndDate`: Enforce constraint: `EndDate == null || StartDate == null || EndDate > StartDate`.
- `Image`: Required (for creation). File size <= 2MB, File extension in (jpg, jpeg, png, webp, gif). Client and API side.

### State Transitions

- **Active / Inactive**: Toggled directly via editing the Banner's `IsActive` bool string.
- **Soft Delete**: Triggered by MediatR Delete command via `IDataConcurrency` context filter processing. `SoftDeleted` flag set to true, `DeletedAt` set to UTC now via interception. Filtered out of queries by default due to EF filter settings in the DbContext.
