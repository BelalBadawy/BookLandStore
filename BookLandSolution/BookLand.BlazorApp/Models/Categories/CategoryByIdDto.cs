
namespace BookLand.BlazorApp.Models.Categories
{
    public record CategoryByIdDto(
    int Id,
    string Name,
    string Slug,
    string? ParentName
);

}
