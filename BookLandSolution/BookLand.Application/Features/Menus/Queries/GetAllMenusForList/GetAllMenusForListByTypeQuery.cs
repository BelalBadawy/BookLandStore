namespace BookLand.Application.Features.Menus.Queries.GetAllMenusForList
{
    public record MenuLookupDto(int Id, string Title);

    public record GetAllMenusForListByTypeQuery(string Type) : IRequest<IResponseWrapper<List<MenuLookupDto>>>;

    public class GetAllMenusForListByTypeQueryHandler
     : IRequestHandler<GetAllMenusForListByTypeQuery, IResponseWrapper<List<MenuLookupDto>>>
    {
        private readonly IApplicationDbContext _applicationDbContext;

        public GetAllMenusForListByTypeQueryHandler(
            IApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public async ValueTask<IResponseWrapper<List<MenuLookupDto>>> Handle(
            GetAllMenusForListByTypeQuery request,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Type))
            {
                return ResponseWrapper<List<MenuLookupDto>>.Fail("Menu type is required.");
            }

            var normalizedType = request.Type.Trim().ToUpperInvariant();

            var menus = await _applicationDbContext.Menus
                .AsNoTracking()
                .Where(m => m.Type.ToUpper() == normalizedType)
                .OrderBy(m => m.SortOrder)
                .Select(m => new MenuLookupDto(m.Id, m.Title))
                .ToListAsync(ct);

            return ResponseWrapper<List<MenuLookupDto>>.Success(menus);
        }
    }
}
