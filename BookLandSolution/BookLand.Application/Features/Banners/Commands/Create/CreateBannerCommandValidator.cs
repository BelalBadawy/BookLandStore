using FluentValidation;

namespace BookLand.Application.Features.Banners.Commands.Create
{
    public class CreateBannerCommandValidator : AbstractValidator<CreateBannerCommand>
    {
        public CreateBannerCommandValidator()
        {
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
        }
    }
}
