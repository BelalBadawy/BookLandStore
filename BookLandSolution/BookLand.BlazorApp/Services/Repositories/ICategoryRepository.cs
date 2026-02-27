using BookLand.BlazorApp.Models;
using BookLand.BlazorApp.Models.Categories;
using BookLand.BlazorApp.Models.Pagination;

namespace BookLand.BlazorApp.Services.Repositories
{
    public interface ICategoryRepository
    {
        Task<ApiResponse<List<CategoryListDto>>> GetAllAsync();
        Task<ApiResponse<List<CategoryListAdminDto>>> GetAllAdminAsync();
        Task<ApiResponse<CategoryByIdDto>> GetByIdAsync(int id);
        Task<ApiResponse<CategoryByIdAdminDto>> GetByIdAdminAsync(int id);
        Task<ApiResponse<List<CategoryLookupModel>>> GetForListAsync();
        Task<ApiResponse<int>> CreateAsync(CategoryDto model);
        Task<ApiResponse> UpdateAsync(UpdateCategoryDto model);
        Task<ApiResponse> DeleteAsync(int id);

        // New: server-side paged query for categories
        Task<ApiResponse<PagedResult<CategoryPagedResponseDto>>> GetCategoriesPagedAsync(PagedFilterRequest request);
        Task<ApiResponse<PagedResult<CategoryPagedAdminResponseDto>>> GetCategoriesPagedAdminAsync(PagedFilterRequest request);
    }
}
