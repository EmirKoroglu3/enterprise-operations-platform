namespace EOP.Application.Administration.Files.Models;

public sealed record FileListItemDto(
    Guid Id, string FileName, string ContentType, long SizeInBytes, int CurrentVersion, Guid? FolderId);

public sealed record FileDetailDto(
    Guid Id, string FileName, string ContentType, long SizeInBytes, int CurrentVersion, Guid? FolderId, IReadOnlyList<FileVersionDto> Versions);

public sealed record FileVersionDto(int VersionNumber, long SizeInBytes, DateTimeOffset CreatedAt, Guid CreatedByUserId);

public sealed record UploadFileRequest(string FileName, string ContentType, Stream Content, Guid? FolderId = null);

public sealed record FileDownloadDto(string FileName, string ContentType, Stream Content);

public sealed record FolderListItemDto(Guid Id, string Name, string Path, Guid? ParentFolderId);

public sealed record CreateFolderRequest(string Name, Guid? ParentFolderId = null);

public sealed record GrantFileAccessRequest(Guid? UserId, Guid? RoleId, string Permission);
