
using BookLand.Application.Features.Categories.Queries;

namespace BookLand.Application.Features.Categories.Queries.GetCategoryById
{
    public record GetCategoryByIdQuery(int Id) : IRequest<IResponseWrapper<CategoryResponse>>;

    public class GetCategoryByIdQueryHandler(IApplicationDbContext applicationDbContext)
        : IRequestHandler<GetCategoryByIdQuery, IResponseWrapper<CategoryResponse>>
    {
        private readonly IApplicationDbContext _applicationDbContext = applicationDbContext;

        public async ValueTask<IResponseWrapper<CategoryResponse>> Handle(GetCategoryByIdQuery request, CancellationToken ct)
        {
            var category = await _applicationDbContext.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

            if (category == null)
            {
                return ResponseWrapper<CategoryResponse>.Fail("Category not found.");
            }

            return ResponseWrapper<CategoryResponse>.Success(category.Adapt<CategoryResponse>());
        }
    }
}
