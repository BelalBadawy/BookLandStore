
using BookLand.Application.Features.Categories.Queries;

namespace BookLand.Application.Features.Categories
{
    public class CategoryMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Category, CategoryResponse>()
                .ConstructUsing(src => new CategoryResponse(
                    src.Id,
                    src.Name,
                    src.Slug,
                    src.ParentId,
                    src.IsActive,
                    src.SortOrder,
                    src.RowVersion
                ));
        }
    }
}
