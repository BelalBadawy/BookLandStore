namespace BookLand.Application.Features.Banners.Commands.Delete
{
    public record DeleteBannerCommand(int Id) : IRequest<IResponseWrapper>, IValidateMe;

    public class DeleteBannerCommandHandler(IApplicationDbContext context, ICacheService cacheService)
        : IRequestHandler<DeleteBannerCommand, IResponseWrapper>
    {
        public async ValueTask<IResponseWrapper> Handle(DeleteBannerCommand request, CancellationToken ct)
        {
            var entity = await context.Banners
                .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

            if (entity == null)
            {
                return ResponseWrapper.Fail("Banner not found.");
            }

            context.Banners.Remove(entity);
            await context.SaveChangesAsync(ct);

            // Invalidate cache
            foreach (var key in BannerCacheKeys.All)
            {
                cacheService.Remove(key);
            }

            return ResponseWrapper.Success("Banner deleted successfully.");
        }
    }
}
