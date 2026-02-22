using BookLand.Application.Interfaces.Common;
using BookLand.Domain.Entities;
using BookLand.Domain.Enums;
using Mapster;
using Mediator;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace BookLand.Application.Features.Banners.Commands.Create
{
    public record CreateBannerCommand(
        string Title,
        string? Subtitle,
        string? Description,
        string Url,
        int DisplayOrder,
        BannerPosition Position,
        BannerPageTarget PageTarget,
        DateTime? StartDate,
        DateTime? EndDate,
        bool IsActive,
        IFormFile Image) : IRequest<IResponseWrapper>, IValidateMe;

    public class CreateBannerCommandHandler(IApplicationDbContext context, ICacheService cacheService)
        : IRequestHandler<CreateBannerCommand, IResponseWrapper>
    {
        public async ValueTask<IResponseWrapper> Handle(CreateBannerCommand request, CancellationToken ct)
        {
            var entity = request.Adapt<Banner>();

            // Handle file upload
            if (request.Image != null)
            {
                var fName = Guid.NewGuid().ToString() + Path.GetExtension(request.Image.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "banners", fName);

                var dir = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir!);
                }

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await request.Image.CopyToAsync(stream, ct);
                }

                entity.ImagePath = $"/images/banners/{fName}";
            }

            await context.Banners.AddAsync(entity, ct);
            await context.SaveChangesAsync(ct);

            foreach (var key in BannerCacheKeys.All)
            {
                cacheService.Remove(key);
            }

            return ResponseWrapper.Success("Banner created successfully.");
        }
    }
}
