using EOP.BuildingBlocks.Storage;
using Microsoft.Extensions.Configuration;

namespace EOP.Infrastructure.Administration;

internal sealed class LocalFileStorageService : IFileStorageService
{
    private readonly string _rootPath;

    public LocalFileStorageService(IConfiguration configuration)
    {
        _rootPath = configuration["FileStorage:LocalPath"] ?? Path.Combine(AppContext.BaseDirectory, "storage");
        Directory.CreateDirectory(_rootPath);
    }

    public async Task<StoredFileReference> UploadAsync(FileUploadRequest request, CancellationToken cancellationToken = default)
    {
        var key = $"{Guid.NewGuid():N}_{SanitizeFileName(request.FileName)}";
        var fullPath = GetFullPath(key);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var fileStream = File.Create(fullPath);
        await request.Content.CopyToAsync(fileStream, cancellationToken);

        var size = new FileInfo(fullPath).Length;
        return new StoredFileReference("local", key, request.FileName, request.ContentType, size, FileStorageProvider.Local);
    }

    public Task<Stream> DownloadAsync(StoredFileReference reference, CancellationToken cancellationToken = default)
    {
        var fullPath = GetFullPath(reference.Key);
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException("Stored file was not found.", fullPath);
        }

        Stream stream = File.OpenRead(fullPath);
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(StoredFileReference reference, CancellationToken cancellationToken = default)
    {
        var fullPath = GetFullPath(reference.Key);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(StoredFileReference reference, CancellationToken cancellationToken = default) =>
        Task.FromResult(File.Exists(GetFullPath(reference.Key)));

    public Task<string> GetPresignedUrlAsync(StoredFileReference reference, TimeSpan expiresIn, CancellationToken cancellationToken = default) =>
        Task.FromResult($"/api/admin/files/download/{Uri.EscapeDataString(reference.Key)}");

    private string GetFullPath(string key) => Path.Combine(_rootPath, key.Replace('/', Path.DirectorySeparatorChar));

    private static string SanitizeFileName(string fileName) =>
        Path.GetFileName(fileName).Replace(Path.DirectorySeparatorChar, '_').Replace('/', '_');
}
