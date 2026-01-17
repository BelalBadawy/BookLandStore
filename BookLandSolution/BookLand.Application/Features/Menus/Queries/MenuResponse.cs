namespace BookLand.Application.Features.Menus.Queries
{
    public record MenuResponse(
        int Id,
        string Title,
        string? Link,
        string Type,
        int? ParentId,
        int SortOrder,
        bool IsActive
    );
}
