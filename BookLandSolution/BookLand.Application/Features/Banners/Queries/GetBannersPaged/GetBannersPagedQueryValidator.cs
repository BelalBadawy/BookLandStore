using BookLand.Application.Dtos.Pagination;
using FluentValidation;

namespace BookLand.Application.Features.Banners.Queries.GetBannersPaged
{
    public class GetBannersPagedQueryValidator : AbstractValidator<GetBannersPagedQuery>
    {
        public GetBannersPagedQueryValidator()
        {
            RuleFor(x => x.PagedFilterRequest.PageNumber)
                .GreaterThanOrEqualTo(1);

            RuleFor(x => x.PagedFilterRequest.PageSize)
                .GreaterThanOrEqualTo(1);
        }
    }
}
