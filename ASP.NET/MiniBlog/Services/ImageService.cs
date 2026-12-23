namespace MiniBlog.Services;

public sealed class ImageService
{
    public const long MaxBytes = 2 * 1024 * 1024;

    private static readonly Dictionary<string, string> AllowedTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".png"] = "image/png",
        [".webp"] = "image/webp",
        [".gif"] = "image/gif"
    };

    private readonly string _uploadsDirectory;

    public ImageService(IWebHostEnvironment environment)
    {
        var webRoot = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        _uploadsDirectory = Path.Combine(webRoot, "uploads", "posts");
        Directory.CreateDirectory(_uploadsDirectory);
    }

    public string? Validate(IFormFile? file, bool required)
    {
        if (file is null || file.Length == 0)
        {
            return required ? "Додайте зображення поста." : null;
        }

        if (file.Length > MaxBytes)
        {
            return "Зображення не може перевищувати 2 МБ.";
        }

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrEmpty(extension) || !AllowedTypes.TryGetValue(extension, out var expectedContentType))
        {
            return "Дозволені формати зображень: JPEG, PNG, WebP або GIF.";
        }

        var contentType = (file.ContentType ?? "").Trim();
        if (!string.Equals(contentType, expectedContentType, StringComparison.OrdinalIgnoreCase))
        {
            return "Тип файлу не відповідає його розширенню.";
        }

        if (!HasValidSignature(file, extension))
        {
            return "Вміст файлу не відповідає формату зображення.";
        }

        return null;
    }

    public async Task<string> SaveAsync(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (extension == ".jpeg")
        {
            extension = ".jpg";
        }

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var path = Path.Combine(_uploadsDirectory, fileName);

        await using (var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
        {
            await file.CopyToAsync(stream);
        }

        return $"/uploads/posts/{fileName}";
    }

    public void DeleteIfUploaded(string imageUrl)
    {
        const string prefix = "/uploads/posts/";
        if (!imageUrl.StartsWith(prefix, StringComparison.Ordinal))
        {
            return;
        }

        var fileName = Path.GetFileName(imageUrl);
        if (string.IsNullOrEmpty(fileName))
        {
            return;
        }

        var path = Path.Combine(_uploadsDirectory, fileName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    private static bool HasValidSignature(IFormFile file, string extension)
    {
        Span<byte> header = stackalloc byte[12];
        var read = 0;

        using (var stream = file.OpenReadStream())
        {
            while (read < header.Length)
            {
                var count = stream.Read(header[read..]);
                if (count == 0)
                {
                    break;
                }

                read += count;
            }
        }

        if (read < 3)
        {
            return false;
        }

        return extension.ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => read >= 8 &&
                      header[..8].SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
            ".gif" => read >= 6 &&
                      (header[..6].SequenceEqual("GIF87a"u8) || header[..6].SequenceEqual("GIF89a"u8)),
            ".webp" => read >= 12 &&
                       header[..4].SequenceEqual("RIFF"u8) &&
                       header[8..12].SequenceEqual("WEBP"u8),
            _ => false
        };
    }
}
