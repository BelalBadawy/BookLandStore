namespace BookLand.Domain.Entities
{
    /// <summary>
    /// Stores application notifications for asynchronous, reliable dispatch.
    /// </summary>
    public class OutboxMessage : BaseEntity<long>
    {
        [Required]
        [StringLength(512)]
        public string Type { get; set; } = string.Empty;

        [Required]
        public string Payload { get; set; } = string.Empty;

        public DateTime OccurredOnUtc { get; set; }

        public DateTime? ProcessedOnUtc { get; set; }

        public int RetryCount { get; set; }

        public DateTime? NextRetryOnUtc { get; set; }

        [StringLength(4000)]
        public string? Error { get; set; }
    }
}
