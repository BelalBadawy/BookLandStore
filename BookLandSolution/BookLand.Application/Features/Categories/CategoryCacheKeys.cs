
namespace BookLand.Application.Features.Categories
{
    public static class CategoryCacheKeys
    {
        public static string GetAll => "categories:all";

        public static IEnumerable<string> All =>
            new[]
            {
                GetAll
            };
    }
}
