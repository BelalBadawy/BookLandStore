using BookLand.Application.Features.Categories.Events;
using BookLand.Application.Interfaces.Common;
using Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace BookLand.Application.Features.Categories.Commands.Create
{
    public record CreateCategoryCommand(
        string Name,
        string Slug,
        int? ParentId,
        bool IsActive,
        int SortOrder
    ) : IRequest<IResponseWrapper<int>>, IValidateMe;

    public class CreateCategoryCommandHandler(IApplicationDbContext applicationDbContext, ICacheService cacheService, IServiceScopeFactory serviceScopeFactory)
       : IRequestHandler<CreateCategoryCommand, IResponseWrapper<int>>
    {
        private readonly IApplicationDbContext _applicationDbContext = applicationDbContext;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;
        public async ValueTask<IResponseWrapper<int>> Handle(CreateCategoryCommand request, CancellationToken ct)
        {
            if (await _applicationDbContext.Categories.AnyAsync(o => o.Name.ToUpper() == request.Name.Trim().ToUpper(), ct))
            {
                return ResponseWrapper<int>.Fail("Category with this name already exists.");
            }

            if (await _applicationDbContext.Categories.AnyAsync(o => o.Slug.ToUpper() == request.Slug.Trim().ToUpper(), ct))
            {
                return ResponseWrapper<int>.Fail("Category with this slug already exists.");
            }

            // Map to entity
            var category = request.Adapt<Category>();

            await _applicationDbContext.Categories.AddAsync(category, ct);
            await _applicationDbContext.SaveChangesAsync(ct);

            foreach (var key in CategoryCacheKeys.All)
            {
                _cacheService.Remove(key);
            }

            // Fire-and-forget with proper scope
            var categoryId = category.Id;
            var serviceScopeFactory = _serviceScopeFactory; // Inject via constructor

            _ = Task.Run(async () =>
            {
                await using (var scope = serviceScopeFactory.CreateAsyncScope())
                {
                    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                    await mediator.Publish(new CategoryCreatedEvent(categoryId));
                }
            }, ct);

            return ResponseWrapper<int>.Success(category.Id, "Category created successfully.");
        }
    }
}
