using BookLand.Application.Interfaces.Common;

namespace BookLand.Application.Features.Menus.Commands.Delete
{
    public record DeleteMenuCommand(int menuId) : IRequest<IResponseWrapper>, IValidateMe;

    public class DeleteMenuCommandCommandHandler(IApplicationDbContext applicationDbContext, ICacheService cacheService)
       : IRequestHandler<DeleteMenuCommand, IResponseWrapper>
    {
        private readonly IApplicationDbContext _applicationDbContext = applicationDbContext;
        private readonly ICacheService _cacheService = cacheService;

        public async ValueTask<IResponseWrapper> Handle(DeleteMenuCommand request, CancellationToken ct)
        {
            if (request.menuId == 0)
            {
                return ResponseWrapper.Fail("Menu Id is required.");
            }

            var menu = await _applicationDbContext.Menus.FirstOrDefaultAsync(o => o.Id == request.menuId, ct);

            if (menu == null)
            {
                return ResponseWrapper.Fail("Menu item not found.");
            }

            if (await _applicationDbContext.Menus.AnyAsync(o => o.ParentId == request.menuId, ct))
            {
                return ResponseWrapper.Fail("Cannot delete menu item with children.");
            }

            _applicationDbContext.Menus.Remove(menu);
            await _applicationDbContext.SaveChangesAsync(ct);

            foreach (var key in MenuCacheKeys.All)
            {
                _cacheService.Remove(key);
            }

            return ResponseWrapper.Success("Menu item successfully deleted.");
        }
    }
}
