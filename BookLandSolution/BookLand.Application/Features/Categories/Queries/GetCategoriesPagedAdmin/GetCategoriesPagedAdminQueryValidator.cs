using BookLand.Application.Dtos.Pagination;

namespace BookLand.Application.Features.Categories.Queries.GetCategoriesPagedAdmin
{
    public class GetCategoriesPagedAdminQueryValidator : AbstractValidator<GetCategoriesPagedAdminQuery>
    {
        public GetCategoriesPagedAdminQueryValidator()
        {
            RuleFor(x => x.PagedFilterRequest)
                .SetValidator(new PagedFilterValidator());
        }
    }
}
