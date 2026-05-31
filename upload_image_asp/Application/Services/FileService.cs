using upload_image_asp.Application.Services.Interface;

namespace upload_image_asp.Application.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;

        public FileService(
            IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string?> UploadImageAsync(
            IFormFile file)
        {
            if (file == null)
                return null;

            var folder =
                Path.Combine(
                    _env.WebRootPath,
                    "uploads");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            var fileName =
                Guid.NewGuid().ToString()
                + Path.GetExtension(file.FileName);

            var filePath =
                Path.Combine(folder, fileName);

            using (var stream =
                new FileStream(
                    filePath,
                    FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/{fileName}";
        }

        public void DeleteImage(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
                return;

            var filePath =
                Path.Combine(
                    _env.WebRootPath,
                    imageUrl.TrimStart('/')
                );

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }


}
