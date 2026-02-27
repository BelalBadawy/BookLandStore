using System;
using System.ComponentModel.DataAnnotations;

namespace BookLand.BlazorApp.Models.Banners
{
    public class BannerResponse
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Subtitle cannot exceed 500 characters")]
        public string? Subtitle { get; set; }

        public string? Description { get; set; }

        public string ImagePath { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        [Required(ErrorMessage = "URL is required")]
        [Url(ErrorMessage = "Please enter a valid URL")]
        public string Url { get; set; } = string.Empty;

        [Required(ErrorMessage = "Position is required")]
        public string Position { get; set; } = string.Empty;

        [Required(ErrorMessage = "Page Target is required")]
        public string PageTarget { get; set; } = string.Empty;

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
