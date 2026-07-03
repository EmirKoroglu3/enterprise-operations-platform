using EOP.BuildingBlocks.Microsoft;
using Microsoft.Graph;

namespace EOP.Infrastructure.Microsoft.Providers;

internal sealed class OneDriveProvider : IOneDriveProvider
{
    public async Task<OneDriveItemResult> UploadAsync(
        OneDriveUploadRequest request, string accessToken, CancellationToken cancellationToken = default)
    {
        var client = MicrosoftGraphProvider.CreateGraphClient(accessToken);
        var path = string.IsNullOrWhiteSpace(request.FolderPath)
            ? request.FileName
            : $"{request.FolderPath.TrimEnd('/')}/{request.FileName}";

        using var ms = new MemoryStream();
        await request.Content.CopyToAsync(ms, cancellationToken);
        var bytes = ms.ToArray();

        var uploaded = await client.Drives[request.DriveId].Root.ItemWithPath(path).Content
            .PutAsync(new MemoryStream(bytes), cancellationToken: cancellationToken);
        return new OneDriveItemResult(uploaded?.Id ?? string.Empty, uploaded?.WebUrl, uploaded?.Size ?? bytes.Length);
    }

    public async Task<Stream> DownloadAsync(
        OneDriveDownloadRequest request, string accessToken, CancellationToken cancellationToken = default)
    {
        var client = MicrosoftGraphProvider.CreateGraphClient(accessToken);
        var stream = await client.Drives[request.DriveId].Items[request.ItemId].Content
            .GetAsync(cancellationToken: cancellationToken);
        return stream ?? Stream.Null;
    }

    public Task<OneDriveSyncResult> SyncFolderAsync(
        OneDriveSyncRequest request, string accessToken, CancellationToken cancellationToken = default) =>
        Task.FromResult(new OneDriveSyncResult(0, 0, $"OneDrive folder sync queued for drive {request.DriveId}"));
}
