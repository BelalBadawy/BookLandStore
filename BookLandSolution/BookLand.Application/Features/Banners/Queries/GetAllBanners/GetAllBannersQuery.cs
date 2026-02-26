using BookLand.Application.Features.Banners.Queries;

namespace BookLand.Application.Features.Banners.Queries.GetAllBanners
{
    public record GetAllBannersQuery : IRequest<IResponseWrapper<List<BannerResponse>>>;

    public class GetAllBannersQueryHandler(IApplicationDbContext context, ICacheService cacheService, IDateTimeService dateTimeService)
        : IRequestHandler<GetAllBannersQuery, IResponseWrapper<List<BannerResponse>>>
    {
        public async ValueTask<IResponseWrapper<List<BannerResponse>>> Handle(GetAllBannersQuery request, CancellationToken ct)
        {
            var now = dateTimeService.NowUtc;
            var timeBucket = now.Ticks / TimeSpan.FromMinutes(5).Ticks;
            var cacheKey = $"{BannerCacheKeys.GetAll}_{timeBucket}";

            if (cacheService.TryGet<List<BannerResponse>>(cacheKey, out var cachedResponse))
            {
                return ResponseWrapper<List<BannerResponse>>.Success(cachedResponse);
            }
            var items = await context.Banners
                .AsNoTracking()
                .Where(x => x.IsActive)
                .Where(x => (x.StartDate == null || now >= x.StartDate) && (x.EndDate == null || now <= x.EndDate))
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ProjectToType<BannerResponse>()
                .ToListAsync(ct);

            cacheService.Set(cacheKey, items);

            return ResponseWrapper<List<BannerResponse>>.Success(items);
        }
    }
}
