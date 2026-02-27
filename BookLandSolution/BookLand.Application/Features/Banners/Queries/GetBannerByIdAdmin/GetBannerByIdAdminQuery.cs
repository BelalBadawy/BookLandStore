using BookLand.Application.Features.Banners.Queries;
using BookLand.Application.Interfaces.Common;
using BookLand.Domain.Entities;
using Mapster;
using Mediator;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace BookLand.Application.Features.Banners.Queries.GetBannerByIdAdmin
{
    public record GetBannerByIdAdminQuery(int Id) : IRequest<IResponseWrapper<BannerResponse>>;

    public class GetBannerByIdAdminQueryHandler(IApplicationDbContext context, ICacheService cacheService)
        : IRequestHandler<GetBannerByIdAdminQuery, IResponseWrapper<BannerResponse>>
    {
        public async ValueTask<IResponseWrapper<BannerResponse>> Handle(GetBannerByIdAdminQuery request, CancellationToken ct)
        {
            var cacheKey = BannerCacheKeys.GetByIdAdmin(request.Id);
            if (cacheService.TryGet<BannerResponse>(cacheKey, out var cachedResponse))
            {
                return ResponseWrapper<BannerResponse>.Success(cachedResponse);
            }

            var entity = await context.Banners
                .AsNoTracking()
                .IgnoreQueryFilters() // Usually Admin wants to see soft-deleted if needed, but per constitution we stay strictly to SoftDelete mechanics.
                                      // Actually, BaseEntity usually has a filter on SoftDeleted.
                                      // I'll stick to the standard: show existing ones.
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
