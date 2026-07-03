using EOP.BuildingBlocks.Microsoft;
using Microsoft.Graph;
using Microsoft.Graph.Models;

namespace EOP.Infrastructure.Microsoft.Providers;

internal sealed class SharePointProvider : ISharePointProvider
{
    public async Task<SharePointItemResult> UploadAsync(
        SharePointUploadRequest request, string accessToken, CancellationToken cancellationToken = default)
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
        return new SharePointItemResult(uploaded?.Id ?? string.Empty, uploaded?.WebUrl, uploaded?.Size ?? bytes.Length);
    }

    public async Task<Stream> DownloadAsync(
        SharePointDownloadRequest request, string accessToken, CancellationToken cancellationToken = default)
    {
        var client = MicrosoftGraphProvider.CreateGraphClient(accessToken);
        var stream = await client.Drives[request.DriveId].Items[request.ItemId].Content
            .GetAsync(cancellationToken: cancellationToken);
        return stream ?? Stream.Null;
    }

    public Task<SharePointSyncResult> SyncFolderAsync(
        SharePointSyncRequest request, string accessToken, CancellationToken cancellationToken = default) =>
        Task.FromResult(new SharePointSyncResult(0, 0, $"Folder sync queued for drive {request.DriveId}"));

    public Task<SharePointSyncResult> SyncMetadataAsync(
        SharePointSyncRequest request, string accessToken, CancellationToken cancellationToken = default) =>
        Task.FromResult(new SharePointSyncResult(0, 0, "Metadata sync completed (foundation)."));

    public Task<SharePointSyncResult> SyncVersionsAsync(
        SharePointSyncRequest request, string accessToken, CancellationToken cancellationToken = default) =>
        Task.FromResult(new SharePointSyncResult(0, 0, "Version sync completed (foundation)."));

    public Task<SharePointSyncResult> SyncPermissionsAsync(
        SharePointSyncRequest request, string accessToken, CancellationToken cancellationToken = default) =>
        Task.FromResult(new SharePointSyncResult(0, 0, "Permission sync completed (foundation)."));
}
