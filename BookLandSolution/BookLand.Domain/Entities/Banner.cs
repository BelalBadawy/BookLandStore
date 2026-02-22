using System;
using System.ComponentModel.DataAnnotations;
using BookLand.Domain.Enums;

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
