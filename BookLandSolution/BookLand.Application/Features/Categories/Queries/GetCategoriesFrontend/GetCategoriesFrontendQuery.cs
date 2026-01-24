using BookLand.Application.Interfaces.Common;

namespace BookLand.Application.Features.Categories.Queries.GetCategoriesFrontend
{
    public record CategoryResponse(
        int Id,
        string Name,
        string Slug,
        int? ParentId,
        int SortOrder
    );

    public record GetCategoriesFrontendQuery : IRequest<IResponseWrapper<List<CategoryResponse>>>;

    public class GetCategoriesFrontendQueryHandler(IApplicationDbContext applicationDbContext)
        : IRequestHandler<GetCategoriesFrontendQuery, IResponseWrapper<List<CategoryResponse>>>
    {
        private readonly IApplicationDbContext _applicationDbContext = applicationDbContext;

        public async ValueTask<IResponseWrapper<List<CategoryResponse>>> Handle(GetCategoriesFrontendQuery request, CancellationToken ct)
        {
            var categories = await _applicationDbContext.Categories
                .AsNoTracking()
                .Where(c => c.IsActive) // Default IsActive = true for frontend
                .OrderBy(c => c.SortOrder)
                .ThenBy(c => c.Name)
                .Select(c => new CategoryResponse(
                    c.Id,
                    c.Name,
                    c.Slug,
                    c.ParentId,
                    c.SortOrder
                ))
                .ToListAsync(ct);

            return ResponseWrapper<List<CategoryResponse>>.Success(categories);
        }
    }
}
