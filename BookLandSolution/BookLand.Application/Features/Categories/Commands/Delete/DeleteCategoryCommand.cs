using BookLand.Application.Features.Categories.Events;
using BookLand.Application.Interfaces.Common;
using Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace BookLand.Application.Features.Categories.Commands.Delete
{
    public record DeleteCategoryCommand(int Id) : IRequest<IResponseWrapper>, IValidateMe;

    public class DeleteCategoryCommandHandler(IApplicationDbContext applicationDbContext, ICacheService cacheService, IServiceScopeFactory serviceScopeFactory)
       : IRequestHandler<DeleteCategoryCommand, IResponseWrapper>
    {
        private readonly IApplicationDbContext _applicationDbContext = applicationDbContext;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;

        public async ValueTask<IResponseWrapper> Handle(DeleteCategoryCommand request, CancellationToken ct)
        {
            if (request.Id == 0)
            {
                return ResponseWrapper.Fail("Category Id is required.");
            }

            var category = await _applicationDbContext.Categories.FirstOrDefaultAsync(o => o.Id == request.Id, ct);

            if (category == null)
            {
                return ResponseWrapper.Fail("Category not found.");
            }

            if (await _applicationDbContext.Categories.AnyAsync(o => o.ParentId == request.Id, ct))
            {
                return ResponseWrapper.Fail("Cannot delete category with children.");
            }

            _applicationDbContext.Categories.Remove(category);
            await _applicationDbContext.SaveChangesAsync(ct);

            foreach (var key in CategoryCacheKeys.All)
            {
                _cacheService.Remove(key);
            }

            // Fire-and-forget for the notification publishing
            // _ = Task.Run(() => _mediator.Publish(new CategoryDeletedEvent(request.Id)));

            // Fire-and-forget with proper scope
            var categoryId = request.Id;
            var serviceScopeFactory = _serviceScopeFactory; // Inject via constructor

            _ = Task.Run(async () =>
            {
                await using (var scope = serviceScopeFactory.CreateAsyncScope())
                {
                    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                    await mediator.Publish(new CategoryDeletedEvent(categoryId));
                }
            }, ct);

            return ResponseWrapper.Success("Category deleted successfully.");
        }
    }
}
