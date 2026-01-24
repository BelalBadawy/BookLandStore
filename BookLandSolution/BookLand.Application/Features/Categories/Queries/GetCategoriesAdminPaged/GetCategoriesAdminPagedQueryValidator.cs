using BookLand.Application.Dtos.Pagination;

namespace BookLand.Application.Features.Categories.Queries.GetCategoriesAdminPaged
{
    public class GetCategoriesAdminPagedQueryValidator : AbstractValidator<GetCategoriesAdminPagedQuery>
    {
        public GetCategoriesAdminPagedQueryValidator()
        {
            RuleFor(x => x.PagedFilterRequest)
                .SetValidator(new PagedFilterValidator());
        }
    }
}
