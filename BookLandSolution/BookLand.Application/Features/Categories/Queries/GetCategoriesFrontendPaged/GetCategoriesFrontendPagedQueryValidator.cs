using BookLand.Application.Dtos.Pagination;

namespace BookLand.Application.Features.Categories.Queries.GetCategoriesFrontendPaged
{
    public class GetCategoriesFrontendPagedQueryValidator : AbstractValidator<GetCategoriesFrontendPagedQuery>
    {
        public GetCategoriesFrontendPagedQueryValidator()
        {
            RuleFor(x => x.PagedFilterRequest)
                .SetValidator(new PagedFilterValidator());
        }
    }
}
