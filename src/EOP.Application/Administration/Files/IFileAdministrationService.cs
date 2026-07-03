using EOP.Application.Administration.Common;
using EOP.Application.Administration.Files.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.Files;

public interface IFileAdministrationService
{
    Task<Result<PaginatedList<FileListItemDto>>> GetFilesAsync(
        PaginationRequest pagination, Guid? folderId, string? search, CancellationToken cancellationToken = default);

    Task<Result<FileDetailDto>> GetFileByIdAsync(Guid fileId, CancellationToken cancellationToken = default);

    Task<Result<Guid>> UploadFileAsync(UploadFileRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteFileAsync(Guid fileId, CancellationToken cancellationToken = default);

    Task<Result<FileDownloadDto>> DownloadFileAsync(Guid fileId, int? version, CancellationToken cancellationToken = default);

    Task<Result<PaginatedList<FolderListItemDto>>> GetFoldersAsync(
        PaginationRequest pagination, Guid? parentFolderId, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateFolderAsync(CreateFolderRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteFolderAsync(Guid folderId, CancellationToken cancellationToken = default);

    Task<Result> GrantFileAccessAsync(Guid fileId, GrantFileAccessRequest request, CancellationToken cancellationToken = default);
}
