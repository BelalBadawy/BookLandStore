using BookLand.Application.Features.Banners.Queries;
using BookLand.Application.Dtos.Pagination;

namespace BookLand.Application.Features.Banners.Queries.GetBannersPaged
{
    public class GetBannersPagedQuery : IRequest<IResponseWrapper<PagedResult<BannerResponse>>>, IValidateMe
    {
        public PagedFilterRequest PagedFilterRequest { get; set; } = new();
    }

    public class GetBannersPagedQueryHandler(IApplicationDbContext context, ICacheService cacheService, IDateTimeService dateTimeService)
        : IRequestHandler<GetBannersPagedQuery, IResponseWrapper<PagedResult<BannerResponse>>>
    {
        public async ValueTask<IResponseWrapper<PagedResult<BannerResponse>>> Handle(GetBannersPagedQuery request, CancellationToken ct)
        {
            var pagedFilter = request.PagedFilterRequest;
            var now = dateTimeService.NowUtc;
            var timeBucket = now.Ticks / TimeSpan.FromMinutes(1).Ticks;
            var cacheKey = BannerCacheKeys.GetPaged($"{pagedFilter}_{timeBucket}");

            if (cacheService.TryGet<PagedResult<BannerResponse>>(cacheKey, out var cachedResponse))
            {
                return ResponseWrapper<PagedResult<BannerResponse>>.Success(cachedResponse);
            }
            var query = context.Banners.AsNoTracking()
                .Where(x => x.IsActive)
                .Where(x => (x.StartDate == null || now >= x.StartDate) && (x.EndDate == null || now <= x.EndDate));

            // Filtering
            if (!string.IsNullOrWhiteSpace(pagedFilter.SearchTerm))
            {
                var term = pagedFilter.SearchTerm.Trim().ToLower();
                query = query.Where(x =>
                    (x.Title != null && x.Title.ToLower().Contains(term)) ||
                    (x.Subtitle != null && x.Subtitle.ToLower().Contains(term)));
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
