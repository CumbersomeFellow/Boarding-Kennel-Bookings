using Microsoft.AspNetCore.Components.Forms;

namespace BoardingKennelBookings.Components.Services
{
    public class ImageService
    {
        private const long MaxSize = 5 * 1024 * 1024; // 5 MB
        private readonly IWebHostEnvironment _env;

        public ImageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> SaveImage(IBrowserFile file)
        {
            var extension = file.ContentType switch
            {
                "image/jpeg" => ".jpg",
                "image/png" => ".png",
                _ => throw new InvalidOperationException("Only JPG and PNG images are allowed.")
            };

            var folder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{extension}";

            await using var input = file.OpenReadStream(MaxSize);
            await using var output = File.Create(Path.Combine(folder, fileName));
            await input.CopyToAsync(output);

            return fileName;
        }
    }
}
