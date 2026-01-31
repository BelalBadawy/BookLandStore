namespace BookLand.BlazorApp.Models.Pagination
{
    public class PagedFilterRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTerm { get; set; }
        public string? SortBy { get; set; }
        public string? SortDirection { get; set; } = "asc";
        public bool? IsActive { get; set; }
    }
}
