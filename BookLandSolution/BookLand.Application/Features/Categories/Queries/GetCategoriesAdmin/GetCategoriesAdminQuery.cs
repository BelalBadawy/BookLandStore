using BookLand.Application.Interfaces.Common;

namespace BookLand.Application.Features.Categories.Queries.GetCategoriesAdmin
{
    public record CategoryResponse(
        int Id,
        string Name,
        string Slug,
        int? ParentId,
        bool IsActive,
        int SortOrder
    );

    public record GetCategoriesAdminQuery : IRequest<IResponseWrapper<List<CategoryResponse>>>;

    public class GetCategoriesAdminQueryHandler(IApplicationDbContext applicationDbContext)
        : IRequestHandler<GetCategoriesAdminQuery, IResponseWrapper<List<CategoryResponse>>>
    {
        private readonly IApplicationDbContext _applicationDbContext = applicationDbContext;

        public async ValueTask<IResponseWrapper<List<CategoryResponse>>> Handle(GetCategoriesAdminQuery request, CancellationToken ct)
        {
            var categories = await _applicationDbContext.Categories
                .AsNoTracking()
                .OrderBy(c => c.SortOrder)
                .ThenBy(c => c.Name)
                .Select(c => new CategoryResponse(
                    c.Id,
                    c.Name,
                    c.Slug,
                    c.ParentId,
                    c.IsActive,
                    c.SortOrder
                ))
                .ToListAsync(ct);

            return ResponseWrapper<List<CategoryResponse>>.Success(categories);
        }
    }
}
