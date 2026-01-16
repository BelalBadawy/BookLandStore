
namespace BookLand.Application.Features.Menus.Queries.GetMenuById
{
    public record GetMenuByIdQuery(int MenuId) : IRequest<IResponseWrapper<MenuResponse>>;

    public class GetMenuByIdQueryHandler(IApplicationDbContext applicationDbContext) : IRequestHandler<GetMenuByIdQuery, IResponseWrapper<MenuResponse>>
    {
        private readonly IApplicationDbContext _applicationDbContext = applicationDbContext;

        public async ValueTask<IResponseWrapper<MenuResponse>> Handle(GetMenuByIdQuery request, CancellationToken ct)
        {

            if (request.MenuId == 0)
            {
                return ResponseWrapper<MenuResponse>.Fail("Menu id is required.");
            }

            var menu = await _applicationDbContext.Menus.FirstOrDefaultAsync(o => o.Id == request.MenuId, ct);

            if (menu == null)
            {
                return ResponseWrapper<MenuResponse>.Fail("Menu item not found.");
            }

            return ResponseWrapper<MenuResponse>.Success(data: menu.Adapt<MenuResponse>());
        }
    }
}
