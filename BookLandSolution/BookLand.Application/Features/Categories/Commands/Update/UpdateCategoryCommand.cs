using BookLand.Application.Features.Categories.Events;
using BookLand.Application.Interfaces.Common;
using BookLand.Domain.Entities;
using Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace BookLand.Application.Features.Categories.Commands.Update
{
    public record UpdateCategoryCommand(
        int Id,
        string Name,
        string Slug,
        int? ParentId,
        bool IsActive,
        int SortOrder,
        byte[] RowVersion
    ) : IRequest<IResponseWrapper>, IValidateMe;

    public class UpdateCategoryCommandHandler(IApplicationDbContext applicationDbContext, ICacheService cacheService, IServiceScopeFactory serviceScopeFactory)
       : IRequestHandler<UpdateCategoryCommand, IResponseWrapper>
    {
        private readonly IApplicationDbContext _applicationDbContext = applicationDbContext;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;

        public async ValueTask<IResponseWrapper> Handle(UpdateCategoryCommand request, CancellationToken ct)
        {
            var category = await _applicationDbContext.Categories.FirstOrDefaultAsync(o => o.Id == request.Id, ct);

            if (category == null)
            {
                return ResponseWrapper.Fail("Category not found.");
            }

            if (await _applicationDbContext.Categories.AnyAsync(o => o.Name.ToUpper() == request.Name.Trim().ToUpper() && o.Id != request.Id, ct))
            {
                return ResponseWrapper.Fail("Category with this name already exists.");
            }

            if (await _applicationDbContext.Categories.AnyAsync(o => o.Slug.ToUpper() == request.Slug.Trim().ToUpper() && o.Id != request.Id, ct))
            {
                return ResponseWrapper.Fail("Category with this slug already exists.");
            }

            // Map properties
            request.Adapt(category);

            try
            {
                _applicationDbContext.Categories.Update(category);
                await _applicationDbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                return ResponseWrapper.Fail("The record you attempted to edit was modified by another user after you got the original value. The edit operation was canceled.");
            }

            foreach (var key in CategoryCacheKeys.All)
            {
                _cacheService.Remove(key);
            }

            // Fire-and-forget with proper scope
            var categoryId = request.Id;
            var serviceScopeFactory = _serviceScopeFactory; // Inject via constructor

            _ = Task.Run(async () =>
            {
                await using (var scope = serviceScopeFactory.CreateAsyncScope())
                {
                    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                    await mediator.Publish(new CategoryUpdatedEvent(categoryId));
                }
            }, ct);


            return ResponseWrapper.Success("Category updated successfully.");
        }
    }
}
