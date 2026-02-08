using BookLand.BlazorApp.Models;
using BookLand.BlazorApp.Models.Categories;
using BookLand.BlazorApp.Models.Pagination;

namespace BlazorApp.Services.Repositories
{
    public interface ICategoryRepository
    {
        Task<ApiResponse<List<CategoryListDto>>> GetAllAsync();
        Task<ApiResponse<List<CategoryListAdminDto>>> GetAllAdminAsync();
        Task<ApiResponse<CategoryByIdDto>> GetByIdAsync(int id);
        Task<ApiResponse<CategoryByIdAdminDto>> GetByIdAdminAsync(int id);
        Task<ApiResponse<List<CategoryLookupModel>>> GetForListAsync();
        Task<ApiResponse<object>> CreateAsync(CategoryDto model);
        Task<ApiResponse<object>> UpdateAsync(UpdateCategoryDto model);
        Task<ApiResponse<object>> DeleteAsync(int id);

        // New: server-side paged query for categories
        Task<ApiResponse<PagedResult<CategoryPagedResponseDto>>> GetCategoriesPagedAsync(PagedFilterRequest request);
        Task<ApiResponse<PagedResult<CategoryPagedAdminResponseDto>>> GetCategoriesPagedAdminAsync(PagedFilterRequest request);
    }
}
