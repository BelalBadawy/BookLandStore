
using BookLand.Application.Features.Categories.Queries;
using BookLand.Application.Features.Categories.Queries.GetCategoryById;
using BookLand.Application.Features.Menus;
using BookLand.Application.Features.Menus.Queries;
using BookLand.Application.Interfaces.Common;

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

    public class GetAllCategoriesQueryHandler(IApplicationDbContext applicationDbContext, ICacheService cacheService)
        : IRequestHandler<GetAllCategoriesQuery, IResponseWrapper<List<CategoryListDto>>>
    {
        private readonly IApplicationDbContext _applicationDbContext = applicationDbContext;
        private readonly ICacheService _cacheService = cacheService;
        public async ValueTask<IResponseWrapper<List<CategoryListDto>>> Handle(GetAllCategoriesQuery request, CancellationToken ct)
        {

            List<CategoryListDto> cachedCategories = null;

            if (_cacheService.TryGet<List<CategoryListDto>>(CategoryCacheKeys.GetAll, out cachedCategories))
            {
                return ResponseWrapper<List<CategoryListDto>>.Success(data: cachedCategories);
            }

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

            if (categories != null && categories.Any())
            {
                _cacheService.Set<List<CategoryListDto>>(CategoryCacheKeys.GetAll, categories);
            }

            return ResponseWrapper<List<CategoryListDto>>.Success(categories);
        }
    }
}
