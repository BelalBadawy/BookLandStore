using BookLand.Application.Features.Banners.Queries;

namespace BookLand.Application.Features.Banners.Queries.GetBannerById
{
    public record GetBannerByIdQuery(int Id) : IRequest<IResponseWrapper<BannerResponse>>;

    public class GetBannerByIdQueryHandler(IApplicationDbContext context, ICacheService cacheService)
        : IRequestHandler<GetBannerByIdQuery, IResponseWrapper<BannerResponse>>
    {
        public async ValueTask<IResponseWrapper<BannerResponse>> Handle(GetBannerByIdQuery request, CancellationToken ct)
        {
            var cacheKey = BannerCacheKeys.GetById(request.Id);
            if (cacheService.TryGet<BannerResponse>(cacheKey, out var cachedResponse))
            {
                return ResponseWrapper<BannerResponse>.Success(cachedResponse);
            }

            var entity = await context.Banners
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

            if (entity == null)
            {
                return ResponseWrapper<BannerResponse>.Fail("Banner not found.");
            }

            var response = entity.Adapt<BannerResponse>();

            cacheService.Set(cacheKey, response);

            return ResponseWrapper<BannerResponse>.Success(response);
        }
    }
}
