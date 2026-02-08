
namespace BookLand.BlazorApp.Models.Categories
{
    public record CategoryPagedResponseDto(
    int Id,
  string Name,
  string Slug,
  int? ParentId,
  int SortOrder
);

}
