using BookLand.BlazorApp.Models;
using BookLand.BlazorApp.Models.Banners;
using BookLand.BlazorApp.Models.Pagination;
using Microsoft.AspNetCore.Components.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookLand.BlazorApp.Services.Repositories
{
    public interface IBannerRepository
    {
        Task<ApiResponse<List<BannerResponse>>> GetAllAsync();
        Task<ApiResponse<List<BannerResponse>>> GetAllAdminAsync();
        Task<ApiResponse<PagedResult<BannerResponse>>> GetBannersPagedAsync(PagedFilterRequest request);
        Task<ApiResponse<PagedResult<BannerResponse>>> GetBannersPagedAdminAsync(PagedFilterRequest request);
        Task<ApiResponse<BannerResponse>> GetByIdAsync(int id);
        Task<ApiResponse<BannerResponse>> GetByIdAdminAsync(int id);
        Task<ApiResponse> CreateAsync(BannerResponse banner, IBrowserFile? image);
        Task<ApiResponse> UpdateAsync(BannerResponse banner, IBrowserFile? image);
        Task<ApiResponse> DeleteAsync(int id);
    }
}
