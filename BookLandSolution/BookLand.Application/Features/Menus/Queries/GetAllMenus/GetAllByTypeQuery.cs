
namespace BookLand.Application.Features.Menus.Queries.GetAllMenus
{
    public record GetAllByTypeQuery(string? Type = null) : IRequest<IResponseWrapper<List<MenuResponse>>>;

    public class GetAllByTypeQueryHandler(IApplicationDbContext applicationDbContext, ICacheService cacheService) : IRequestHandler<GetAllByTypeQuery, IResponseWrapper<List<MenuResponse>>>
    {
        private readonly IApplicationDbContext _applicationDbContext = applicationDbContext;
        private readonly ICacheService _cacheService = cacheService;

        public async ValueTask<IResponseWrapper<List<MenuResponse>>> Handle(GetAllByTypeQuery request, CancellationToken ct)
        {
            List<MenuResponse> cachedMenus = null;

            if (_cacheService.TryGet<List<MenuResponse>>(MenuCacheKeys.ByType(request.Type), out cachedMenus))
            {
                return ResponseWrapper<List<MenuResponse>>.Success(data: cachedMenus);
            }

            var menus = await _applicationDbContext.Menus
                    .Where(
                            m => request.Type == null ||
                            m.Type.ToUpper() == request.Type.Trim().ToUpper()
                          ).AsNoTracking()
                    .OrderBy(x => x.SortOrder)
                    .ToListAsync(ct);

            if (menus != null && menus.Any())
            {
                _cacheService.Set(
                    cacheKey: MenuCacheKeys.ByType(request.Type),
                    value: menus);
            }

            return ResponseWrapper<List<MenuResponse>>.Success(data: menus.Adapt<List<MenuResponse>>());
        }
    }
}
