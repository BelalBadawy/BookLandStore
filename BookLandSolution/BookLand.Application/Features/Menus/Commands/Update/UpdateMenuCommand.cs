using BookLand.Application.Interfaces.Common;

namespace BookLand.Application.Features.Menus.Commands.Update
{
    public record UpdateMenuCommand(
        int Id,
        string Title,
        string? Link,
        string Type,
        int? ParentId,
        int SortOrder,
        bool IsActive
    ) : IRequest<IResponseWrapper>, IValidateMe;

    public class UpdateMenuCommandCommandHandler(IApplicationDbContext applicationDbContext, ICacheService cacheService)
       : IRequestHandler<UpdateMenuCommand, IResponseWrapper>
    {
        private readonly IApplicationDbContext _applicationDbContext = applicationDbContext;
        private readonly ICacheService _cacheService = cacheService;

        public async ValueTask<IResponseWrapper> Handle(UpdateMenuCommand request, CancellationToken ct)
        {
            if (_applicationDbContext.Menus.Any(o =>
                    o.Title.ToUpper() == request.Title.Trim().ToUpper()
                 && o.Type.ToUpper() == request.Type.Trim().ToUpper()
                 && o.Id != request.Id)
               )
            {
                return ResponseWrapper.Fail("Menu item already exist with this type.");
            }

            // Fetch existing menu
            var menu = await _applicationDbContext.Menus.FirstOrDefaultAsync(o => o.Id == request.Id, ct);

            if (menu == null)
            {
                return ResponseWrapper.Fail("Menu item not found.");
            }

            // Update values
            request.Adapt(menu);

            _applicationDbContext.Menus.Update(menu);
            await _applicationDbContext.SaveChangesAsync(ct);

            foreach (var key in MenuCacheKeys.All)
            {
                _cacheService.Remove(key);
            }

            return ResponseWrapper.Success("Menu item updated successfully.");
        }
    }
}
