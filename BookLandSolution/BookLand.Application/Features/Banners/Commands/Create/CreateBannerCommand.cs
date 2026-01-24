namespace BookLand.Application.Features.Banners.Commands.Create
{
    public record CreateBannerCommand(
        string? Title,
        string? SubTitle,
        string? ImageName,
        short? Priority,
        string? Link,
        string? Position,
        bool IsActive) : IRequest<IResponseWrapper>, IValidateMe;

    public class CreateBannerCommandHandler(IApplicationDbContext context, ICacheService cacheService)
        : IRequestHandler<CreateBannerCommand, IResponseWrapper>
    {
        public async ValueTask<IResponseWrapper> Handle(CreateBannerCommand request, CancellationToken ct)
        {
            var entity = request.Adapt<Banner>();

            await context.Banners.AddAsync(entity, ct);
            await context.SaveChangesAsync(ct);

            // Invalidate cache
            foreach (var key in BannerCacheKeys.All)
            {
                cacheService.Remove(key);
            }

            return ResponseWrapper.Success("Banner created successfully.");
        }
    }
}
