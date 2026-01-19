namespace BookLand.Application.Features.Categories.Queries
{
    public record CategoryResponse(
        int Id,
        string Name,
        string Slug,
        int? ParentId,
        bool IsActive,
        int SortOrder,
        byte[] RowVersion
    );
}
