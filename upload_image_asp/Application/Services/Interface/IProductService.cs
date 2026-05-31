using upload_image_asp.Application.Common;
using upload_image_asp.Application.DTOs.Request;
using upload_image_asp.Application.DTOs.Response;

namespace upload_image_asp.Application.Services.Interface
{
    public interface IProductService
    {
        Task<ApiResponse<List<ProductResponseDto>>>
            GetAllAsync();

        Task<ApiResponse<ProductResponseDto>>
            GetByIdAsync(int id);

        Task<ApiResponse<ProductResponseDto>>
            CreateAsync(ProductCreateDto dto);

        Task<ApiResponse<ProductResponseDto>>
            UpdateAsync(
                int id,
                ProductUpdateDto dto);

        Task<ApiResponse<bool>>
            DeleteAsync(int id);
    }
}