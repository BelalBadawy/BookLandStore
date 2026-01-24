using FluentValidation;

namespace BookLand.Application.Features.Banners.Commands.Update
{
    public class UpdateBannerCommandValidator : AbstractValidator<UpdateBannerCommand>
    {
        public UpdateBannerCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0);

            RuleFor(v => v.Title)
                .MaximumLength(200);

            RuleFor(v => v.SubTitle)
                .MaximumLength(1000);

            RuleFor(v => v.ImageName)
                .MaximumLength(50);

            RuleFor(v => v.Link)
                .MaximumLength(100);

            RuleFor(v => v.Position)
                .MaximumLength(50);

            RuleFor(x => x.RowVersion)
                .NotEmpty();
        }
    }
}
