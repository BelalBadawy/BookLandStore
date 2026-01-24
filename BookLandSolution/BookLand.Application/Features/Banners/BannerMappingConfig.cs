using BookLand.Application.Features.Banners.Queries;
using BookLand.Domain.Entities;
using Mapster;

namespace BookLand.Application.Features.Banners
{
    public class BannerMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Banner, BannerResponse>();
        }
    }
}
