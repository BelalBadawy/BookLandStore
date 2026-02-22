using BookLand.Application.Features.Banners.Queries;

namespace BookLand.Application.Features.Banners.Queries.GetBannerById
{
    public record GetBannerByIdQuery(int Id) : IRequest<IResponseWrapper<BannerResponse>>;

    public class GetBannerByIdQueryHandler(IApplicationDbContext context, ICacheService cacheService, IDateTimeService dateTimeService)
        : IRequestHandler<GetBannerByIdQuery, IResponseWrapper<BannerResponse>>
    {
        public async ValueTask<IResponseWrapper<BannerResponse>> Handle(GetBannerByIdQuery request, CancellationToken ct)
        {
            var cacheKey = BannerCacheKeys.GetById(request.Id);
            if (cacheService.TryGet<BannerResponse>(cacheKey, out var cachedResponse))
            {
                return ResponseWrapper<BannerResponse>.Success(cachedResponse);
            }

            var now = dateTimeService.NowUtc;
            var entity = await context.Banners
                .AsNoTracking()
                .Where(x => x.IsActive)
                .Where(x => (x.StartDate == null || now >= x.StartDate) && (x.EndDate == null || now <= x.EndDate))
                .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

            if (entity == null)
            {
                return ResponseWrapper<BannerResponse>.Fail("Banner not found or is currently unavailable.");
            }

            var response = entity.Adapt<BannerResponse>();

            cacheService.Set(cacheKey, response);

            return ResponseWrapper<BannerResponse>.Success(response);
        }
    }
}
