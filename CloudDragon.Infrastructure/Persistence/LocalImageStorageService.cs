using CloudDragon.Application.Interfaces;

namespace CloudDragon.Infrastructure.Persistence
{
    public class LocalImageStorageService : IImageStorageService
    {
        public async Task<Stream?> GetImageAsync(string imagePath)
        {
            if (!File.Exists(imagePath)) return null;
            return new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        }

        public async Task<string> SaveImageAsync(Stream imageStream, string fileName, string contentType, string userId)
        {
            var folder = Path.Combine("wwwroot", "images", userId ?? "default");
            Directory.CreateDirectory(folder);
            var filePath = Path.Combine(folder, fileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                await imageStream.CopyToAsync(fileStream);
            }
            return $"/images/{userId}/{fileName}";
        }

        public async Task DeleteImageAsync(string imagePath)
        {
            var path = Path.Combine("wwwroot", imagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}