using BookLand.Application.Dtos.Pagination;
using BookLand.Application.Features.Banners.Queries;
using BookLand.Application.Interfaces.Common;
using Mapster;
using Mediator;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BookLand.Application.Features.Banners.Queries.GetBannersPagedAdmin
{
    public class GetBannersPagedAdminQuery : IRequest<IResponseWrapper<PagedResult<BannerResponse>>>, IValidateMe
    {
        public PagedFilterRequest PagedFilterRequest { get; set; } = new();
    }

    public class GetBannersPagedAdminQueryHandler(IApplicationDbContext context, ICacheService cacheService)
        : IRequestHandler<GetBannersPagedAdminQuery, IResponseWrapper<PagedResult<BannerResponse>>>
    {
        public async ValueTask<IResponseWrapper<PagedResult<BannerResponse>>> Handle(GetBannersPagedAdminQuery request, CancellationToken ct)
        {
            var pagedFilter = request.PagedFilterRequest;
            var cacheKey = BannerCacheKeys.GetPagedAdmin(pagedFilter.ToString() ?? "");
            if (cacheService.TryGet<PagedResult<BannerResponse>>(cacheKey, out var cachedResponse))
            {
                return ResponseWrapper<PagedResult<BannerResponse>>.Success(cachedResponse);
            }

            var query = context.Banners.AsNoTracking();

            // Filtering
            if (!string.IsNullOrWhiteSpace(pagedFilter.SearchTerm))
            {
                var term = pagedFilter.SearchTerm.Trim().ToLower();
                query = query.Where(x =>
                    (x.Title != null && x.Title.ToLower().Contains(term)) ||
                    (x.Subtitle != null && x.Subtitle.ToLower().Contains(term)));
            }

            if (pagedFilter.IsActive.HasValue)
            {
                query = query.Where(x => x.IsActive == pagedFilter.IsActive.Value);
            }

            // Sorting
            query = pagedFilter.SortBy?.ToLower() switch
            {
                "title" => pagedFilter.SortDirection == "desc"
                    ? query.OrderByDescending(x => x.Title)
                    : query.OrderBy(x => x.Title),
                "displayorder" => pagedFilter.SortDirection == "desc"
                    ? query.OrderByDescending(x => x.DisplayOrder)
                    : query.OrderBy(x => x.DisplayOrder),
                "position" => pagedFilter.SortDirection == "desc"
                    ? query.OrderByDescending(x => x.Position)
                    : query.OrderBy(x => x.Position),
                _ => query.OrderBy(x => x.Id)
            };

            // Pagination
            var totalCount = await query.CountAsync(ct);
            var items = await query
                .Skip((pagedFilter.PageNumber - 1) * pagedFilter.PageSize)
                .Take(pagedFilter.PageSize)
                .ProjectToType<BannerResponse>()
                .ToListAsync(ct);

            var result = PagedResult<BannerResponse>.Create(items, totalCount, pagedFilter.PageNumber, pagedFilter.PageSize);

            cacheService.Set(cacheKey, result);

            return ResponseWrapper<PagedResult<BannerResponse>>.Success(result);
        }
    }
}
