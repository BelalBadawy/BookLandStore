using FluentValidation;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Linq;

namespace BookLand.Application.Features.Banners.Commands.Update
{
    public class UpdateBannerCommandValidator : AbstractValidator<UpdateBannerCommand>
    {
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        private const int MaxImageSizeBytes = 2 * 1024 * 1024; // 2MB

        public UpdateBannerCommandValidator()
        {
            RuleFor(v => v.Title)
                .MaximumLength(100)
                .NotEmpty();

            RuleFor(v => v.Url)
                .NotEmpty();

            RuleFor(v => v.DisplayOrder)
                .GreaterThanOrEqualTo(0);

            RuleFor(v => v.Image)
                .Must(HaveValidImageExtension).WithMessage($"File type not supported. Allowed: {string.Join(", ", _allowedExtensions)}")
                .When(v => v.Image != null)
                .Must(HaveValidImageSize).WithMessage("File exceeds 2MB.")
                .When(v => v.Image != null);

            RuleFor(v => v)
                .Must(v => v.EndDate == null || v.StartDate == null || v.EndDate > v.StartDate)
                .WithMessage("End Date must be after Start Date.");
        }

        private bool HaveValidImageExtension(IFormFile? file)
        {
            if (file == null) return true;
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return _allowedExtensions.Contains(extension);
        }

        private bool HaveValidImageSize(IFormFile? file)
        {
            if (file == null) return true;
            return file.Length <= MaxImageSizeBytes;
        }
    }
}
