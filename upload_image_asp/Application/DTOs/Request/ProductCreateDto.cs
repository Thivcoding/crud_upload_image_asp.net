namespace upload_image_asp.Application.DTOs.Request

{
    public class ProductCreateDto
    {
        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public IFormFile? Image { get; set; }
    }
}
