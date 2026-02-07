using BookLand.Application.Dtos.Pagination;

namespace BookLand.Application.Features.Categories.Queries.GetCategoriesFrontendPaged
{
    public class GetCategoriesPagedQueryValidator : AbstractValidator<GetCategoriesPagedQuery>
    {
        public GetCategoriesPagedQueryValidator()
        {
            RuleFor(x => x.PagedFilterRequest)
                .SetValidator(new PagedFilterValidator());
        }
    }
}
