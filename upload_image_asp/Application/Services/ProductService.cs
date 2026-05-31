using AutoMapper;
using upload_image_asp.Application.Common;
using upload_image_asp.Application.DTOs.Request;
using upload_image_asp.Application.DTOs.Response;
using upload_image_asp.Application.Services.Interface;
using upload_image_asp.Domain.Models;
using upload_image_asp.Infrastructure.Repositories.Interface;

namespace upload_image_asp.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        public ProductService(
            IProductRepository repo,
            IFileService fileService,
            IMapper mapper)
        {
            _repo = repo;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<ApiResponse<List<ProductResponseDto>>>
            GetAllAsync()
        {
            var products =
                await _repo.GetAllAsync();

            var response =
                _mapper.Map<List<ProductResponseDto>>
                (products);

            return new ApiResponse<List<ProductResponseDto>>
            {
                Success = true,
                Message = "Products retrieved successfully",
                Data = response
            };
        }

        public async Task<ApiResponse<ProductResponseDto>>
            GetByIdAsync(int id)
        {
            var product =
                await _repo.GetByIdAsync(id);

            if (product == null)
            {
                return new ApiResponse<ProductResponseDto>
                {
                    Success = false,
                    Message = "Product not found"
                };
            }

            var response =
                _mapper.Map<ProductResponseDto>
                (product);

            return new ApiResponse<ProductResponseDto>
            {
                Success = true,
                Message = "Product retrieved successfully",
                Data = response
            };
        }

        public async Task<ApiResponse<ProductResponseDto>>
            CreateAsync(ProductCreateDto dto)
        {
            string? imageUrl = null;

            if (dto.Image != null)
            {
                imageUrl =
                    await _fileService
                    .UploadImageAsync(dto.Image);
            }

            var product =
                _mapper.Map<Product>(dto);

            product.ImageUrl = imageUrl;

            await _repo.CreateAsync(product);

            var response =
                _mapper.Map<ProductResponseDto>
                (product);

            return new ApiResponse<ProductResponseDto>
            {
                Success = true,
                Message = "Product created successfully",
                Data = response
            };
        }

        public async Task<ApiResponse<ProductResponseDto>>
            UpdateAsync(int id, ProductUpdateDto dto)
        {
            var product =
                await _repo.GetByIdAsync(id);

            if (product == null)
            {
                return new ApiResponse<ProductResponseDto>
                {
                    Success = false,
                    Message = "Product not found"
                };
            }

            // update text fields
            product.Name = dto.Name;
            product.Price = dto.Price;

            // HANDLE IMAGE UPDATE
            if (dto.Image != null)
            {
                // 1. delete old image
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    _fileService.DeleteImage(product.ImageUrl);
                }

                // 2. upload new image
                product.ImageUrl =
                    await _fileService.UploadImageAsync(dto.Image);
            }

            await _repo.UpdateAsync(product);

            return new ApiResponse<ProductResponseDto>
            {
                Success = true,
                Message = "Product updated successfully",
                Data = _mapper.Map<ProductResponseDto>(product)
            };
        }

        public async Task<ApiResponse<bool>>
             DeleteAsync(int id)
        {
            var product =
                await _repo.GetByIdAsync(id);

            if (product == null)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Product not found",
                    Data = false
                };
            }

            // DELETE IMAGE FIRST
            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                _fileService.DeleteImage(product.ImageUrl);
            }

            // delete DB
            await _repo.DeleteAsync(id);

            return new ApiResponse<bool>
            {
                Success = true,
                Message = "Product deleted successfully",
                Data = true
            };
        }
    }
}