
namespace BookLand.BlazorApp.Models.Categories
{
    public record CategoryByIdAdminDto(
     int Id,
  string Name,
  string Slug,
  int? ParentId,
  string? ParentName,
  bool IsActive,
  byte[] RowVersion,
  int SortOrder
);

}
