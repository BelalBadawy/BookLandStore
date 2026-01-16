namespace BookLand.Application.Features.Menus
{
    public static class MenuCacheKeys
    {
        public static string ByType(string type) => $"menus:list:type:{type.ToUpper()}";

        public static IEnumerable<string> All =>
            new[]
            {
            ByType("TOP"),
            ByType("BOTTOM"),
            };
    }
}
