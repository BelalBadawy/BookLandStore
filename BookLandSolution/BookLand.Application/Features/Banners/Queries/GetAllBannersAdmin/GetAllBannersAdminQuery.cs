using BookLand.Application.Features.Banners.Queries;
using BookLand.Application.Interfaces.Common;
using Mapster;
using Mediator;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BookLand.Application.Features.Banners.Queries.GetAllBannersAdmin
{
    public record GetAllBannersAdminQuery : IRequest<IResponseWrapper<List<BannerResponse>>>;

    public class GetAllBannersAdminQueryHandler(IApplicationDbContext context, ICacheService cacheService)
        : IRequestHandler<GetAllBannersAdminQuery, IResponseWrapper<List<BannerResponse>>>
    {
        public async ValueTask<IResponseWrapper<List<BannerResponse>>> Handle(GetAllBannersAdminQuery request, CancellationToken ct)
        {
            var cacheKey = BannerCacheKeys.GetAllAdmin;
            if (cacheService.TryGet<List<BannerResponse>>(cacheKey, out var cachedResponse))
            {
                return ResponseWrapper<List<BannerResponse>>.Success(cachedResponse);
            }

            var items = await context.Banners
                .AsNoTracking()
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ProjectToType<BannerResponse>()
                .ToListAsync(ct);

            cacheService.Set(cacheKey, items);

            return ResponseWrapper<List<BannerResponse>>.Success(items);
        }
    }
}
