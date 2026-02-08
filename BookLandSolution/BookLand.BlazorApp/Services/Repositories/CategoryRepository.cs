using BookLand.BlazorApp.Models;
using BookLand.BlazorApp.Models.Categories;
using BookLand.BlazorApp.Models.Pagination;
using BookLand.BlazorApp.Services;
using Microsoft.Extensions.Caching.Memory;

namespace BlazorApp.Services.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly IApiClient _apiClient;
        private readonly IMemoryCache _cache;
        private readonly ILoggingService _logger;

        private const string CacheKeyPrefix = "categories_";
        private const string LookupCacheKey = "categories_lookup";
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(30);

        public CategoryRepository(IApiClient apiClient, IMemoryCache cache, ILoggingService logger)
        {
            _apiClient = apiClient;
            _cache = cache;
            _logger = logger;
        }

        public async Task<ApiResponse<List<CategoryListDto>>> GetAllAsync()
        {
            string cacheKey = $"{CacheKeyPrefix}{"all"}";

            if (_cache.TryGetValue(cacheKey, out ApiResponse<List<CategoryListDto>>? cachedResponse) && cachedResponse != null)
            {
                _logger.LogDebug("Cache HIT for category list: {Key}", cacheKey);
                return cachedResponse;
            }

            _logger.LogInformation("Cache MISS for category list: {Key}. Fetching from API...", cacheKey);
            var url = "v1/categories";
            var response = await _apiClient.GetAsync<List<CategoryListDto>>(url);

            if (response.IsSuccessful)
            {
                _cache.Set(cacheKey, response, _cacheExpiration);
            }

            return response;
        }

        public async Task<ApiResponse<List<CategoryListAdminDto>>> GetAllAdminAsync()
        {
            string cacheKey = $"{CacheKeyPrefix}{"admin_all"}";

            if (_cache.TryGetValue(cacheKey, out ApiResponse<List<CategoryListAdminDto>>? cachedResponse) && cachedResponse != null)
            {
                _logger.LogDebug("Cache HIT for category list Admin: {Key}", cacheKey);
                return cachedResponse;
            }

            _logger.LogInformation("Cache MISS for category list Admin: {Key}. Fetching from API...", cacheKey);
            var url = "v1/categories/admin";
            var response = await _apiClient.GetAsync<List<CategoryListAdminDto>>(url);

            if (response.IsSuccessful)
            {
                _cache.Set(cacheKey, response, _cacheExpiration);
            }

            return response;
        }

        public async Task<ApiResponse<CategoryByIdDto>> GetByIdAsync(int id)
        {
            _logger.LogDebug("Fetching category details for ID: {Id}", id);
            return await _apiClient.GetAsync<CategoryByIdDto>($"v1/categories/{id}");
        }
        public async Task<ApiResponse<CategoryByIdAdminDto>> GetByIdAdminAsync(int id)
        {
            _logger.LogDebug("Fetching category details for ID: {Id}", id);
            return await _apiClient.GetAsync<CategoryByIdAdminDto>($"v1/categories/{id}/admin");
        }

        public async Task<ApiResponse<List<CategoryLookupModel>>> GetForListAsync()
        {
            if (_cache.TryGetValue(LookupCacheKey, out ApiResponse<List<CategoryLookupModel>>? cachedResponse) && cachedResponse != null)
            {
                _logger.LogDebug("Cache HIT for category lookup");
                return cachedResponse;
            }

            _logger.LogInformation("Cache MISS for category lookup. Fetching from API...");
            var response = await _apiClient.GetAsync<List<CategoryLookupModel>>("v1/categories/for-list");

            if (response.IsSuccessful)
            {
                _cache.Set(LookupCacheKey, response, _cacheExpiration);
            }

            return response;
        }

        public async Task<ApiResponse<object>> CreateAsync(CategoryDto model)
        {
            _logger.LogInformation("Creating new category: {Name}", model.Name);
            var response = await _apiClient.PostAsync<object>("v1/categories", model);

            if (response.IsSuccessful)
            {
                InvalidateCache();
            }

            return response;
        }

        public async Task<ApiResponse<object>> UpdateAsync(UpdateCategoryDto model)
        {
            _logger.LogInformation("Updating category ID: {Id}", model.Id);
            var response = await _apiClient.PutAsync<object>("v1/categories", model);

            if (response.IsSuccessful)
            {
                InvalidateCache();
            }

            return response;
        }

        public async Task<ApiResponse<object>> DeleteAsync(int id)
        {
            _logger.LogInformation("Deleting category ID: {Id}", id);
            var response = await _apiClient.DeleteAsync<object>($"v1/categories/{id}");

            if (response.IsSuccessful)
            {
                InvalidateCache();
            }

            return response;
        }

        public async Task<ApiResponse<PagedResult<CategoryPagedResponseDto>>> GetCategoriesPagedAsync(PagedFilterRequest request)
        {
            // Build query string from request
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

            var url = $"v1/categories/paged?{string.Join('&', qs)}";
            _logger.LogInformation("Fetching paged categories: {Url}", url);

            var response = await _apiClient.GetAsync<PagedResult<CategoryPagedResponseDto>>(url);
            return response;
        }

        public async Task<ApiResponse<PagedResult<CategoryPagedAdminResponseDto>>> GetCategoriesPagedAdminAsync(PagedFilterRequest request)
        {
            // Build query string from request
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

            var url = $"v1/categories/paged/admin?{string.Join('&', qs)}";
            _logger.LogInformation("Fetching paged categories: {Url}", url);

            var response = await _apiClient.GetAsync<PagedResult<CategoryPagedAdminResponseDto>>(url);
            return response;
        }
        private void InvalidateCache()
        {
            _logger.LogInformation("Invalidating category cache keys due to modification.");
            _cache.Remove($"{CacheKeyPrefix}all");
            _cache.Remove($"{CacheKeyPrefix}admin_all");
            _cache.Remove(LookupCacheKey);
        }


    }
}
