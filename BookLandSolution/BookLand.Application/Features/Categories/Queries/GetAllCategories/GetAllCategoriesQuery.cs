
using BookLand.Application.Features.Categories.Queries;
using BookLand.Application.Features.Categories.Queries.GetCategoryById;

namespace BookLand.Application.Features.Categories.Queries.GetAllCategories
{
    public record CategoryListDto(
      int Id,
      string Name,
      string Slug,
      int? ParentId,
      int SortOrder

  //,string? ParentName
  );

    public record GetAllCategoriesQuery : IRequest<IResponseWrapper<List<CategoryListDto>>>;

    public class GetAllCategoriesQueryHandler(IApplicationDbContext applicationDbContext)
        : IRequestHandler<GetAllCategoriesQuery, IResponseWrapper<List<CategoryListDto>>>
    {
        private readonly IApplicationDbContext _applicationDbContext = applicationDbContext;

        public async ValueTask<IResponseWrapper<List<CategoryListDto>>> Handle(GetAllCategoriesQuery request, CancellationToken ct)
        {
            var categories = await _applicationDbContext.Categories
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.SortOrder)
                .Select(x => new CategoryListDto(
                                     x.Id,
                                     x.Name,
                                     x.Slug,
                                     x.ParentId,
                                     x.SortOrder
                                 //  ,x.Parent != null ? x.Parent.Name : null // Generates efficient SQL and handles nulls automatically
                                 ))
                .ToListAsync(ct);

            return ResponseWrapper<List<CategoryListDto>>.Success(categories);
        }
    }
}
