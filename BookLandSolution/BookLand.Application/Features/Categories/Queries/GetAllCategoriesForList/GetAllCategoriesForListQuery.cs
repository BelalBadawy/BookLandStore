
using BookLand.Application.Features.Categories.Queries.GetCategoriesAdmin;
using Mapster;

namespace BookLand.Application.Features.Categories.Queries
{
    public record GetAllCategoriesForListQuery : IRequest<IResponseWrapper<List<CategoryLookupDto>>>;

    public class GetAllCategoriesForListQueryHandler(IApplicationDbContext applicationDbContext) : IRequestHandler<GetAllCategoriesForListQuery, IResponseWrapper<List<CategoryLookupDto>>>
    {
        private readonly IApplicationDbContext _applicationDbContext = applicationDbContext;
        public async ValueTask<IResponseWrapper<List<CategoryLookupDto>>> Handle(GetAllCategoriesForListQuery request, CancellationToken cancellationToken)
        {
            var categories = await _applicationDbContext.Categories
                  .AsNoTracking()
                  .Where(c => c.IsActive)
                  .OrderBy(c => c.SortOrder)
                  .ThenBy(c => c.Name)
                  .Select(c => new CategoryLookupDto(
                      c.Id,
                      c.Name
                  ))
                  .ToListAsync(cancellationToken);

            return ResponseWrapper<List<CategoryLookupDto>>.Success(categories);
        }
    }
}
