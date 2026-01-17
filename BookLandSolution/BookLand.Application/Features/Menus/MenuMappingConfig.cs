using BookLand.Application.Features.Menus.Queries;
using BookLand.Application.Features.Menus.Queries.GetAllMenusForList;

namespace BookLand.Application.Features.Menus
{
    public class MenuMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Menu, MenuResponse>()
                .ConstructUsing(src => new MenuResponse(
                    src.Id,
                    src.Title,
                    src.Link,
                    src.Type,
                    src.ParentId,
                    src.SortOrder,
                    src.IsActive
                ));

            config.NewConfig<Menu, MenuLookupDto>()
                .ConstructUsing(src => new MenuLookupDto(
                    src.Id,
                    src.Title
                ));
        }
    }
}
