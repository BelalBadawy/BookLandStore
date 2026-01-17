using BookLand.Application.Dtos.Pagination;
using BookLand.Application.Interfaces.Common;

namespace BookLand.Application.Features.Categories.Queries.GetCategoriesPaged
{
    public class GetCategoriesPagedQuery : IRequest<IResponseWrapper<PagedResult<CategoryResponse>>>, IValidateMe
    {
        public PagedFilterRequest PagedFilterRequest { get; set; } = new();
    }

    public class GetCategoriesPagedQueryHandler(IApplicationDbContext applicationDbContext)
        : IRequestHandler<GetCategoriesPagedQuery, IResponseWrapper<PagedResult<CategoryResponse>>>
    {
        private readonly IApplicationDbContext _applicationDbContext = applicationDbContext;

        public async ValueTask<IResponseWrapper<PagedResult<CategoryResponse>>> Handle(GetCategoriesPagedQuery request, CancellationToken ct)
        {
            var pagedFilter = request.PagedFilterRequest;
            var categoriesQuery = _applicationDbContext.Categories.AsNoTracking();

            // 1. Filtering
            if (!string.IsNullOrWhiteSpace(pagedFilter.SearchTerm))
            {
                var term = pagedFilter.SearchTerm.Trim().ToLower();
                categoriesQuery = categoriesQuery.Where(c =>
                    c.Name.ToLower().Contains(term) ||
                    c.Slug.ToLower().Contains(term));
            }

            if (pagedFilter.IsActive.HasValue)
            {
                categoriesQuery = categoriesQuery.Where(c => c.IsActive == pagedFilter.IsActive.Value);
            }

            // 2. Sorting
            categoriesQuery = pagedFilter.SortBy?.ToLower() switch
            {
                "name" => pagedFilter.SortDirection == "desc"
                    ? categoriesQuery.OrderByDescending(c => c.Name)
                    : categoriesQuery.OrderBy(c => c.Name),
                "slug" => pagedFilter.SortDirection == "desc"
                    ? categoriesQuery.OrderByDescending(c => c.Slug)
                    : categoriesQuery.OrderBy(c => c.Slug),
                "sortorder" => pagedFilter.SortDirection == "desc"
                    ? categoriesQuery.OrderByDescending(c => c.SortOrder)
                    : categoriesQuery.OrderBy(c => c.SortOrder),
                "id" => pagedFilter.SortDirection == "desc"
                    ? categoriesQuery.OrderByDescending(c => c.Id)
                    : categoriesQuery.OrderBy(c => c.Id),
                _ => pagedFilter.SortDirection == "desc"
                    ? categoriesQuery.OrderByDescending(c => c.SortOrder).ThenBy(c => c.Name)
                    : categoriesQuery.OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            };

            // 3. Pagination
            var totalCount = await categoriesQuery.CountAsync(ct);

            var categories = await categoriesQuery
                .Skip((pagedFilter.PageNumber - 1) * pagedFilter.PageSize)
                .Take(pagedFilter.PageSize)
                .ProjectToType<CategoryResponse>()
                .ToListAsync(ct);

            var pagedResult = PagedResult<CategoryResponse>.Create(
                categories,
                totalCount,
                pagedFilter.PageNumber,
                pagedFilter.PageSize);

            return ResponseWrapper<PagedResult<CategoryResponse>>.Success(pagedResult);
        }
    }
}
