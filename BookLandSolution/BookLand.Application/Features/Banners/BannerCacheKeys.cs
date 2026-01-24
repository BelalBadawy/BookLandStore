namespace BookLand.Application.Features.Banners
{
    public static class BannerCacheKeys
    {
        public static string GetAll => "banners:all";
        public static string GetById(int id) => $"banners:get-by-id:{id}";
        public static string GetPaged(string filter) => $"banners:paged:{filter}";

        public static IEnumerable<string> All => new List<string>
        {
            GetAll,
            "banners:get-by-id",
            "banners:paged"
        };
    }
}
