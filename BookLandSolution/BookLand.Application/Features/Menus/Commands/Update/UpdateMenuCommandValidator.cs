namespace BookLand.Application.Features.Menus.Commands.Update
{
    public class UpdateMenuCommandValidator : AbstractValidator<UpdateMenuCommand>
    {
        public UpdateMenuCommandValidator()
        {

            RuleFor(x => x)
           .NotNull()
           .WithMessage("Menu data is required.");

            RuleFor(x => x.Id)
              .NotEmpty().WithMessage("Menu ID is required.");

            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Title is required.")
                .MaximumLength(200)
                .WithMessage("Title cannot exceed 200 characters.");

            RuleFor(x => x.Type)
                .NotEmpty()
                .WithMessage("Type is required.")
                .Must(type => type == "Top" || type == "Bottom")
                .WithMessage("Type must be either 'Top' or 'Bottom'.");

            RuleFor(x => x.SortOrder)
                .GreaterThanOrEqualTo(0)
                .WithMessage("SortOrder must be zero or a positive number.");

            RuleFor(x => x.Link)
                .NotNull()
                .WithMessage("Link is required.")
                .NotEmpty()
                .WithMessage("Link is required.")
                .MaximumLength(500)
                .WithMessage("Link cannot exceed 500 characters.");
        }
    }
}
