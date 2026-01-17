
using BookLand.Application.Features.Categories.Queries;

namespace BookLand.Application.Features.Categories.Queries.GetAllCategories
{
    public record GetAllCategoriesQuery : IRequest<IResponseWrapper<List<CategoryResponse>>>;

    public class GetAllCategoriesQueryHandler(IApplicationDbContext applicationDbContext)
        : IRequestHandler<GetAllCategoriesQuery, IResponseWrapper<List<CategoryResponse>>>
    {
        private readonly IApplicationDbContext _applicationDbContext = applicationDbContext;

        public async ValueTask<IResponseWrapper<List<CategoryResponse>>> Handle(GetAllCategoriesQuery request, CancellationToken ct)
        {
            var categories = await _applicationDbContext.Categories
                .AsNoTracking()
                .OrderBy(x => x.SortOrder)
                .ProjectToType<CategoryResponse>()
                .ToListAsync(ct);

            return ResponseWrapper<List<CategoryResponse>>.Success(categories);
        }
    }
}
