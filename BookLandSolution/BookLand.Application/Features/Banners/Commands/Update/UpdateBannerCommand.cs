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

namespace BookLand.Application.Features.Banners.Commands.Update
{
    public record UpdateBannerCommand(
        int Id,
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
        IFormFile? Image) : IRequest<IResponseWrapper>, IValidateMe;

    public class UpdateBannerCommandHandler(IApplicationDbContext context, ICacheService cacheService)
        : IRequestHandler<UpdateBannerCommand, IResponseWrapper>
    {
        public async ValueTask<IResponseWrapper> Handle(UpdateBannerCommand request, CancellationToken ct)
        {
            var entity = await context.Banners.FindAsync(new object[] { request.Id }, ct);

            if (entity == null)
            {
                return ResponseWrapper.Fail("Banner not found.");
            }

            request.Adapt(entity);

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

                // Keep the old image logic out of scope to avoid overcomplicating MVP
                entity.ImagePath = $"/images/banners/{fName}";
            }

            context.Banners.Update(entity);
            await context.SaveChangesAsync(ct);

            foreach (var key in BannerCacheKeys.All)
            {
                cacheService.Remove(key);
            }

            return ResponseWrapper.Success("Banner updated successfully.");
        }
    }
}
