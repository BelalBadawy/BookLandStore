using System;
using BookLand.Domain.Enums;

namespace BookLand.Application.Features.Banners.Queries
{
    public record BannerResponse(
        int Id,
        string Title,
        string? Subtitle,
        string? Description,
        string ImagePath,
        int DisplayOrder,
        string Url,
        BannerPosition Position,
        BannerPageTarget PageTarget,
        DateTime? StartDate,
        DateTime? EndDate,
        bool IsActive,
        byte[] RowVersion);
}
