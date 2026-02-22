namespace BookLand.BlazorApp.Models.Categories
{
    public record CategoryListDto(
                        int Id,
                        string Name,
                        string Slug,
                        int? ParentId,
                        int SortOrder

                        );
}
