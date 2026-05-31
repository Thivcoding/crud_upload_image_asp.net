namespace upload_image_asp.Application.Services.Interface
{
    public interface IFileService
    {
        Task<string?> UploadImageAsync(IFormFile file);

        void DeleteImage(string imageUrl);
    }
}
