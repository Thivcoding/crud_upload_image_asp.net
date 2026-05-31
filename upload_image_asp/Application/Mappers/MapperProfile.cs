using AutoMapper;
using upload_image_asp.Application.DTOs.Request;
using upload_image_asp.Application.DTOs.Response;
using upload_image_asp.Domain.Models;

namespace upload_image_asp.Application.Mappers
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<ProductCreateDto, Product>();
            CreateMap<ProductUpdateDto, Product>();
            CreateMap<Product, ProductResponseDto>();
        }
    }
}
