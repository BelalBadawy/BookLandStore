using FluentValidation;

namespace BookLand.Application.Features.Banners.Commands.Delete
{
    public class DeleteBannerCommandValidator : AbstractValidator<DeleteBannerCommand>
    {
        public DeleteBannerCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Banner Id must be greater than 0.");
        }
    }
}
