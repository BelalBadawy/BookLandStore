using BookLand.Application.Features.Banners.Queries;

namespace BookLand.Application.Features.Banners.Queries.GetAllBanners
{
    public record GetAllBannersQuery : IRequest<IResponseWrapper<List<BannerResponse>>>;

    public class GetAllBannersQueryHandler(IApplicationDbContext context, ICacheService cacheService)
        : IRequestHandler<GetAllBannersQuery, IResponseWrapper<List<BannerResponse>>>
    {
        public async ValueTask<IResponseWrapper<List<BannerResponse>>> Handle(GetAllBannersQuery request, CancellationToken ct)
        {
            var cacheKey = BannerCacheKeys.GetAll;
            if (cacheService.TryGet<List<BannerResponse>>(cacheKey, out var cachedResponse))
            {
                return ResponseWrapper<List<BannerResponse>>.Success(cachedResponse);
            }

            var items = await context.Banners
                .AsNoTracking()
                .OrderBy(x => x.Priority)
                .ThenBy(x => x.Id)
                .ProjectToType<BannerResponse>()
                .ToListAsync(ct);

            cacheService.Set(cacheKey, items);

            return ResponseWrapper<List<BannerResponse>>.Success(items);
        }
    }
}
