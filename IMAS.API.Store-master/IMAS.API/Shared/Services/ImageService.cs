using Microsoft.Extensions.Options;

namespace IMAS.API.Shared.Services
{
    public interface IImageService
    {
        Task<(string fileName, string fileUrl)> UploadImageAsync(IFormFile file);
        Task<bool> DeleteImageAsync(string fileName);
        string GenerateFileName(string originalFileName);
        bool ValidateImage(IFormFile file);
    }
    public class ImageService : IImageService
    {
        private readonly ImageUploadConfig _config;
        private readonly IWebHostEnvironment _environment;

        public ImageService(IOptions<ImageUploadConfig> config, IWebHostEnvironment environment)
        {
            _config = config.Value;
            _environment = environment;
        }

        public bool ValidateImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            // Check file size
            if (file.Length > _config.MaxFileSize)
                return false;

            // Check file extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !_config.AllowedExtensions.Contains(extension))
                return false;

            // Check MIME type
            var allowedMimeTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
            if (!allowedMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
                return false;

            return true;
        }

        public string GenerateFileName(string originalFileName)
        {
            var extension = Path.GetExtension(originalFileName);
            var fileName = $"{Guid.NewGuid():N}{extension}";
            return fileName;
        }

        public async Task<(string fileName, string fileUrl)> UploadImageAsync(IFormFile file)
        {
            if (!ValidateImage(file))
                throw new InvalidOperationException("Invalid image file");

            var fileName = GenerateFileName(file.FileName);
            var uploadPath = Path.Combine(_environment.ContentRootPath, _config.UploadPath);

            // Ensure directory exists
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var fileUrl = $"{_config.BaseUrl}/{fileName}";
            return (fileName, fileUrl);
        }

        public async Task<bool> DeleteImageAsync(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return false;

            var filePath = Path.Combine(_environment.ContentRootPath, _config.UploadPath, fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }

            return false;
        }
    }

    public class ImageUploadConfig
    {
        public string UploadPath { get; set; } = "uploads/images/stok";
        public string[] AllowedExtensions { get; set; } = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        public long MaxFileSize { get; set; } = 5 * 1024 * 1024; // 5MB
        public string BaseUrl { get; set; } = "/uploads/images/stok";
    }
}
