namespace BookLand.Application.Features.Banners.Commands.Update
{
    public record UpdateBannerCommand(
        int Id,
        string? Title,
        string? SubTitle,
        string? ImageName,
        short? Priority,
        string? Link,
        string? Position,
        bool IsActive,
        byte[] RowVersion) : IRequest<IResponseWrapper>, IValidateMe;

    public class UpdateBannerCommandHandler(IApplicationDbContext context, ICacheService cacheService)
        : IRequestHandler<UpdateBannerCommand, IResponseWrapper>
    {
        public async ValueTask<IResponseWrapper> Handle(UpdateBannerCommand request, CancellationToken ct)
        {
            var entity = await context.Banners
                .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

            if (entity == null)
            {
                return ResponseWrapper.Fail("Banner not found.");
            }

            request.Adapt(entity);

            context.Banners.Update(entity);
            await context.SaveChangesAsync(ct);

            // Invalidate cache
            foreach (var key in BannerCacheKeys.All)
            {
                cacheService.Remove(key);
            }

            return ResponseWrapper.Success("Banner updated successfully.");
        }
    }
}
