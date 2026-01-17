using BookLand.Application.Interfaces.Common;

namespace BookLand.Application.Features.Menus.Commands.Create
{
    public record CreateMenuCommand(
        string Title,
        string? Link,
        string Type,
        int? ParentId,
        int SortOrder,
        bool IsActive
    ) : IRequest<IResponseWrapper>, IValidateMe;

    public class CreateMenuCommandCommandHandler(IApplicationDbContext applicationDbContext, ICacheService cacheService)
       : IRequestHandler<CreateMenuCommand, IResponseWrapper>
    {
        private readonly IApplicationDbContext _applicationDbContext = applicationDbContext;
        private readonly ICacheService _cacheService = cacheService;
        public async ValueTask<IResponseWrapper> Handle(CreateMenuCommand request, CancellationToken ct)
        {
            if (_applicationDbContext.Menus.Any(o =>
                    o.Title.ToUpper() == request.Title.Trim().ToUpper()
                 && o.Type.ToUpper() == request.Type.Trim().ToUpper())
               )
            {
                return ResponseWrapper.Fail("Menu item already exist with this type.");
            }

            // Map to entity
            var menu = request.Adapt<Menu>();

            await _applicationDbContext.Menus.AddAsync(menu, ct);
            await _applicationDbContext.SaveChangesAsync(ct);

            foreach (var key in MenuCacheKeys.All)
            {
                _cacheService.Remove(key);
            }

            return ResponseWrapper.Success("Menu item added successfully.");
        }
    }
}
