using BookLand.BlazorApp.Models;
using BookLand.BlazorApp.Models.Categories;
using BookLand.BlazorApp.Models.Pagination;

namespace BlazorApp.Services.Repositories
{
    public interface ICategoryRepository
    {
        Task<ApiResponse<List<CategoryResponse>>> GetAllAsync(bool? isActive = null);
        Task<ApiResponse<CategoryResponse>> GetByIdAsync(int id);
        Task<ApiResponse<List<CategoryLookupModel>>> GetForListAsync();
        Task<ApiResponse<object>> CreateAsync(CategoryDto model);
        Task<ApiResponse<object>> UpdateAsync(UpdateCategoryDto model);
        Task<ApiResponse<object>> DeleteAsync(int id);

        // New: server-side paged query for categories
        Task<ApiResponse<PagedResult<CategoryResponse>>> GetCategoriesPagedAsync(PagedFilterRequest request);
    }
}
