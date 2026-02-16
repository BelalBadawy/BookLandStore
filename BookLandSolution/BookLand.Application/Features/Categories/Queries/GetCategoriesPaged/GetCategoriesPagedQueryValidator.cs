using BookLand.Application.Dtos.Pagination;
using BookLand.Application.Features.Categories.Queries.GetCategoriesPaged;

namespace BookLand.Application.Features.Categories.Queries.GetCategoriesPaged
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
