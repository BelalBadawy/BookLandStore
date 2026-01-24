namespace BookLand.Application.Features.Banners.Queries
{
    public record BannerResponse(
        int Id,
        string? Title,
        string? SubTitle,
        string? ImageName,
        short? Priority,
        string? Link,
        string? Position,
        bool IsActive,
        byte[] RowVersion);
}
