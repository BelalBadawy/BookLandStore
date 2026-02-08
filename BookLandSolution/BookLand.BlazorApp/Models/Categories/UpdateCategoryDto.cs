using System.ComponentModel.DataAnnotations;

namespace BookLand.BlazorApp.Models.Categories
{
    public class UpdateCategoryDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Category name is required")]
        [StringLength(150, ErrorMessage = "Category name cannot exceed 150 characters")]
        public string Name { get; set; } = string.Empty;

        [StringLength(150, ErrorMessage = "Slug cannot exceed 150 characters")]
        public string? Slug { get; set; }
        public int? ParentId { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public byte[] RowVersion { get; set; }
    }
}
