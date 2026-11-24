using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace WebApplication1.Services;

public sealed record StoredCloudAsset(string SecureUrl, string PublicId);

public sealed class CloudinaryMediaStorage
{
    private readonly Cloudinary? _cloudinary;
    private readonly HttpClient _httpClient;

    public bool IsConfigured => _cloudinary is not null;

    public CloudinaryMediaStorage(IConfiguration configuration, IHttpClientFactory httpClientFactory)
    {
        // Cloudinary's console value should be copied verbatim, but accept the
        // common documentation style that wraps URL parts in angle brackets.
        var cloudinaryUrl = configuration["CLOUDINARY_URL"]?.Trim().Replace("<", "").Replace(">", "");
        if (!string.IsNullOrWhiteSpace(cloudinaryUrl))
        {
            _cloudinary = new Cloudinary(cloudinaryUrl);
            _cloudinary.Api.Secure = true;
        }
        _httpClient = httpClientFactory.CreateClient(nameof(CloudinaryMediaStorage));
    }

    public async Task<StoredCloudAsset> UploadAsync(IFormFile file, string folder, CancellationToken cancellationToken = default)
    {
        if (_cloudinary is null)
            throw new InvalidOperationException("Облачният Cloudinary акаунт не е настроен. Добавете CLOUDINARY_URL към средата на API.");

        var extension = Path.GetExtension(Path.GetFileName(file.FileName)).ToLowerInvariant();
        var publicId = $"{folder}/{Guid.NewGuid():N}";
        await using var stream = file.OpenReadStream();
        var description = new FileDescription(Path.GetFileName(file.FileName), stream);
        UploadResult result;

        if (file.ContentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase))
        {
            result = await _cloudinary.UploadAsync(new VideoUploadParams
            {
                File = description,
                PublicId = publicId,
                Type = "authenticated"
            }, cancellationToken);
        }
        else
        {
            result = await _cloudinary.UploadAsync(new ImageUploadParams
            {
                File = description,
                PublicId = publicId,
                Type = "authenticated"
            }, cancellationToken);
        }

        if (result.Error is not null || result.SecureUrl is null)
            throw new InvalidOperationException(result.Error?.Message ?? "Cloudinary не върна URL за качения файл.");

        return new StoredCloudAsset(result.SecureUrl.ToString(), result.PublicId);
    }

    public async Task<byte[]> DownloadAsync(string publicId, string originalUrl, string contentType, CancellationToken cancellationToken = default)
    {
        if (_cloudinary is null) throw new InvalidOperationException("Cloudinary не е конфигуриран.");
        var uri = new Uri(originalUrl);
        var extension = Path.GetExtension(uri.AbsolutePath);
        var isVideo = contentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase);
        var urlBuilder = isVideo ? _cloudinary.Api.UrlVideoUp : _cloudinary.Api.UrlImgUp;
        var signedUrl = urlBuilder.Type("authenticated").Signed(true).BuildUrl(publicId + extension);
        using var response = await _httpClient.GetAsync(signedUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Cloudinary не успя да върне файла (HTTP {(int)response.StatusCode}).");
        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }
}
