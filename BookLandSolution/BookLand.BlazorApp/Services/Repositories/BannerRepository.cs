using BookLand.BlazorApp.Models;
using BookLand.BlazorApp.Models.Banners;
using BookLand.BlazorApp.Models.Pagination;
using BookLand.BlazorApp.Services;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace BookLand.BlazorApp.Services.Repositories
{
    public class BannerRepository : IBannerRepository
    {
        private readonly IApiClient _apiClient;
        private readonly IMemoryCache _cache;
        private readonly ILoggingService _logger;

        private const string CacheKeyPrefix = "banners_";
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(10);

        public BannerRepository(IApiClient apiClient, IMemoryCache cache, ILoggingService logger)
        {
            _apiClient = apiClient;
            _cache = cache;
            _logger = logger;
        }

        public async Task<ApiResponse<List<BannerResponse>>> GetAllAsync()
        {
            string cacheKey = $"{CacheKeyPrefix}all";
            if (_cache.TryGetValue(cacheKey, out ApiResponse<List<BannerResponse>>? cached) && cached != null)
                return cached;

            var response = await _apiClient.GetAsync<List<BannerResponse>>("v1/banners");
            if (response.IsSuccessful) _cache.Set(cacheKey, response, _cacheExpiration);
            return response;
        }

        public async Task<ApiResponse<List<BannerResponse>>> GetAllAdminAsync()
        {
            string cacheKey = $"{CacheKeyPrefix}admin_all";
            if (_cache.TryGetValue(cacheKey, out ApiResponse<List<BannerResponse>>? cached) && cached != null)
                return cached;

            var response = await _apiClient.GetAsync<List<BannerResponse>>("v1/banners/admin");
            if (response.IsSuccessful) _cache.Set(cacheKey, response, _cacheExpiration);
            return response;
        }

        public async Task<ApiResponse<PagedResult<BannerResponse>>> GetBannersPagedAsync(PagedFilterRequest request)
        {
            var url = $"v1/banners/paged?{ToQueryString(request)}";
            return await _apiClient.GetAsync<PagedResult<BannerResponse>>(url);
        }

        public async Task<ApiResponse<PagedResult<BannerResponse>>> GetBannersPagedAdminAsync(PagedFilterRequest request)
        {
            var url = $"v1/banners/paged/admin?{ToQueryString(request)}";
            return await _apiClient.GetAsync<PagedResult<BannerResponse>>(url);
        }

        public async Task<ApiResponse<BannerResponse>> GetByIdAsync(int id)
        {
            return await _apiClient.GetAsync<BannerResponse>($"v1/banners/{id}");
        }

        public async Task<ApiResponse<BannerResponse>> GetByIdAdminAsync(int id)
        {
            return await _apiClient.GetAsync<BannerResponse>($"v1/banners/{id}/admin");
        }

        public async Task<ApiResponse> CreateAsync(BannerResponse banner, IBrowserFile? image)
        {
            using var content = new MultipartFormDataContent();
            AddBannerToContent(content, banner);

            if (image != null)
            {
                var fileContent = new StreamContent(image.OpenReadStream(2097152)); // 2MB limit
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(image.ContentType);
                content.Add(fileContent, "Image", image.Name);
            }

            var response = await _apiClient.PostAsync("v1/banners", content);
            if (response.IsSuccessful) InvalidateCache();
            return response;
        }

        public async Task<ApiResponse> UpdateAsync(BannerResponse banner, IBrowserFile? image)
        {
            using var content = new MultipartFormDataContent();
            content.Add(new StringContent(banner.Id.ToString()), "Id");
            AddBannerToContent(content, banner);

            if (image != null)
            {
                var fileContent = new StreamContent(image.OpenReadStream(2097152));
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(image.ContentType);
                content.Add(fileContent, "Image", image.Name);
            }

            var response = await _apiClient.PutAsync("v1/banners", content);
            if (response.IsSuccessful) InvalidateCache();
            return response;
        }

        public async Task<ApiResponse> DeleteAsync(int id)
        {
            var response = await _apiClient.DeleteAsync($"v1/banners/{id}");
            if (response.IsSuccessful) InvalidateCache();
            return response;
        }

        private void AddBannerToContent(MultipartFormDataContent content, BannerResponse banner)
        {
            content.Add(new StringContent(banner.Title ?? ""), "Title");
            content.Add(new StringContent(banner.Subtitle ?? ""), "Subtitle");
            content.Add(new StringContent(banner.Description ?? ""), "Description");
            content.Add(new StringContent(banner.Url ?? ""), "Url");
            content.Add(new StringContent(banner.DisplayOrder.ToString()), "DisplayOrder");
            content.Add(new StringContent(banner.Position ?? ""), "Position");
            content.Add(new StringContent(banner.PageTarget ?? ""), "PageTarget");
            content.Add(new StringContent(banner.IsActive.ToString()), "IsActive");

            if (banner.StartDate.HasValue)
                content.Add(new StringContent(banner.StartDate.Value.ToString("O")), "StartDate");

            if (banner.EndDate.HasValue)
                content.Add(new StringContent(banner.EndDate.Value.ToString("O")), "EndDate");
        }

        private string ToQueryString(PagedFilterRequest request)
        {
            var qs = new List<string>
            {
                $"pageNumber={request.PageNumber}",
                $"pageSize={request.PageSize}"
            };

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
                qs.Add($"searchTerm={Uri.EscapeDataString(request.SearchTerm)}");

            if (!string.IsNullOrWhiteSpace(request.SortBy))
                qs.Add($"sortBy={Uri.EscapeDataString(request.SortBy)}");

            if (!string.IsNullOrWhiteSpace(request.SortDirection))
                qs.Add($"sortDirection={Uri.EscapeDataString(request.SortDirection)}");

            if (request.IsActive.HasValue)
                qs.Add($"isActive={request.IsActive.Value}");

            return string.Join('&', qs);
        }

        private void InvalidateCache()
        {
            _cache.Remove($"{CacheKeyPrefix}all");
            _cache.Remove($"{CacheKeyPrefix}admin_all");
        }
    }
}
