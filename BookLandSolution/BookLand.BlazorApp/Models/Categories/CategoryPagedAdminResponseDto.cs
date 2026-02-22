
namespace BookLand.BlazorApp.Models.Categories
{
    public record CategoryPagedAdminResponseDto(
 int Id,
        string Name,
        string Slug,
        int? ParentId,
        string? ParentName,
        bool IsActive,
        int SortOrder
);

}
