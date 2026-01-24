namespace BookLand.Domain.Entities
{
    /// <summary>
    /// Represents a banner displayed on the website.
    /// </summary>
    public class Banner : BaseEntity<int>, IFullEntity
    {
        /// <summary>
        /// Main title of the banner.
        /// </summary>
        [StringLength(200)]
        public string? Title { get; set; }

        /// <summary>
        /// Secondary text or description for the banner.
        /// </summary>
        [StringLength(1000)]
        public string? SubTitle { get; set; }

        /// <summary>
        /// Path or filename of the banner image.
        /// </summary>
        [StringLength(50)]
        public string? ImageName { get; set; }

        /// <summary>
        /// Display priority for ordering banners.
        /// </summary>
        public short? Priority { get; set; }

        /// <summary>
        /// Optional link associated with the banner.
        /// </summary>
        [StringLength(100)]
        public string? Link { get; set; }

        /// <summary>
        /// Target location/slot where the banner should be displayed.
        /// </summary>
        [StringLength(50)]
        public string? Position { get; set; }

        /// <summary>
        /// Indicates if the banner is active and should be displayed.
        /// </summary>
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
