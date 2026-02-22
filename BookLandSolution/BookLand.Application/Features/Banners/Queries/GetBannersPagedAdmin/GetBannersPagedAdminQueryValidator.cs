using BookLand.Application.Dtos.Pagination;
using FluentValidation;

namespace BookLand.Application.Features.Banners.Queries.GetBannersPagedAdmin
{
    public class GetBannersPagedAdminQueryValidator : AbstractValidator<GetBannersPagedAdminQuery>
    {
        public GetBannersPagedAdminQueryValidator()
        {
            RuleFor(x => x.PagedFilterRequest.PageNumber)
                .GreaterThanOrEqualTo(1);

            RuleFor(x => x.PagedFilterRequest.PageSize)
                .GreaterThanOrEqualTo(1);
        }
    }
}
