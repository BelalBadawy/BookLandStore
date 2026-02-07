using System.ComponentModel.DataAnnotations;

namespace BookLand.BlazorApp.Models.Categories
{
    public class CategoryDto
    {
        [Required(ErrorMessage = "Category name is required")]
        [StringLength(150, ErrorMessage = "Category name cannot exceed 150 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Slug is required")]
        [StringLength(150, ErrorMessage = "Slug cannot exceed 150 characters")]
        public string? Slug { get; set; }

        public int? ParentCategoryId { get; set; }

        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
