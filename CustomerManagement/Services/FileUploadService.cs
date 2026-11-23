using Microsoft.AspNetCore.Components.Forms;

namespace CustomerManagement.Services
{
    public class FileUploadService
    {
        private readonly IWebHostEnvironment _env;

        public FileUploadService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> SaveFileAsync(IBrowserFile file, string folder = "products", long maxAllowedSize = 50 * 1024 * 1024)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(uploadsFolder);

            var ext = Path.GetExtension(file.Name);
            var uniqueFileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploadsFolder, uniqueFileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.OpenReadStream(maxAllowedSize).CopyToAsync(stream);

            return $"/uploads/{folder}/{uniqueFileName}";
        }

        public async Task<string> ReplaceFileAsync(IBrowserFile newFile, string? oldRelativePath, string folder = "products", long maxAllowedSize = 50 * 1024 * 1024)
        {
            var newRelativePath = await SaveFileAsync(newFile, folder, maxAllowedSize);
            DeleteFile(oldRelativePath);
            return newRelativePath;
        }

        public void DeleteFile(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return;

            var cleanPath = relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_env.WebRootPath, cleanPath);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}
