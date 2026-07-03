using EOP.Application.Administration.Common;
using EOP.Application.Administration.Files;
using EOP.Application.Administration.Files.Models;
using EOP.Application.Common.Models;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Storage;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Administration.Entities;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Administration;

internal sealed class FileAdministrationService : IFileAdministrationService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IFileStorageService _fileStorageService;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public FileAdministrationService(
        ApplicationDbContext dbContext,
        IFileStorageService fileStorageService,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork)
    {
        _dbContext = dbContext;
        _fileStorageService = fileStorageService;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PaginatedList<FileListItemDto>>> GetFilesAsync(
        PaginationRequest pagination, Guid? folderId, string? search, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<FileListItemDto>>();
        }

        var query = _dbContext.StoredFiles.AsQueryable();
        if (folderId.HasValue)
        {
            query = query.Where(file => file.FolderId == folderId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(file => file.FileName.ToLower().Contains(term));
        }

        var projected = query
            .OrderByDescending(file => file.CreatedAt)
            .Select(file => new FileListItemDto(file.Id, file.FileName, file.ContentType, file.SizeInBytes, file.CurrentVersion, file.FolderId));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<FileDetailDto>> GetFileByIdAsync(Guid fileId, CancellationToken cancellationToken = default)
    {
        var file = await _dbContext.StoredFiles
            .Include(f => f.Versions)
            .FirstOrDefaultAsync(f => f.Id == fileId, cancellationToken);

        if (file is null)
        {
            return Result.Failure<FileDetailDto>(Error.NotFound("Admin.Files.NotFound", "File was not found."));
        }

        var versions = file.Versions
            .OrderByDescending(version => version.VersionNumber)
            .Select(version => new FileVersionDto(version.VersionNumber, version.SizeInBytes, version.CreatedAt, version.CreatedByUserId))
            .ToList();

        return Result.Success(new FileDetailDto(
            file.Id, file.FileName, file.ContentType, file.SizeInBytes, file.CurrentVersion, file.FolderId, versions));
    }

    public async Task<Result<Guid>> UploadFileAsync(UploadFileRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        var reference = await _fileStorageService.UploadAsync(
            new FileUploadRequest(request.FileName, request.ContentType, request.Content, request.FolderId?.ToString()),
            cancellationToken);

        var file = StoredFile.Create(
            tenantId,
            request.FileName,
            request.ContentType,
            reference.SizeInBytes,
            reference.Key,
            userId,
            _dateTimeProvider.UtcNow,
            request.FolderId);

        await _dbContext.StoredFiles.AddAsync(file, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(file.Id);
    }

    public async Task<Result> DeleteFileAsync(Guid fileId, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var file = await _dbContext.StoredFiles.FirstOrDefaultAsync(f => f.Id == fileId, cancellationToken);
        if (file is null)
        {
            return Result.Failure(Error.NotFound("Admin.Files.NotFound", "File was not found."));
        }

        file.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<FileDownloadDto>> DownloadFileAsync(Guid fileId, int? version, CancellationToken cancellationToken = default)
    {
        var file = await _dbContext.StoredFiles
            .Include(f => f.Versions)
            .FirstOrDefaultAsync(f => f.Id == fileId, cancellationToken);

        if (file is null)
        {
            return Result.Failure<FileDownloadDto>(Error.NotFound("Admin.Files.NotFound", "File was not found."));
        }

        var storageKey = file.StorageKey;
        if (version.HasValue)
        {
            var fileVersion = file.Versions.FirstOrDefault(v => v.VersionNumber == version.Value);
            if (fileVersion is null)
            {
                return Result.Failure<FileDownloadDto>(Error.NotFound("Admin.Files.VersionNotFound", "File version was not found."));
            }

            storageKey = fileVersion.StorageKey;
        }

        var reference = new StoredFileReference("local", storageKey, file.FileName, file.ContentType, file.SizeInBytes, FileStorageProvider.Local);
        var stream = await _fileStorageService.DownloadAsync(reference, cancellationToken);
        return Result.Success(new FileDownloadDto(file.FileName, file.ContentType, stream));
    }

    public async Task<Result<PaginatedList<FolderListItemDto>>> GetFoldersAsync(
        PaginationRequest pagination, Guid? parentFolderId, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<FolderListItemDto>>();
        }

        var query = _dbContext.FileFolders.AsQueryable();
        if (parentFolderId.HasValue)
        {
            query = query.Where(folder => folder.ParentFolderId == parentFolderId.Value);
        }
        else
        {
            query = query.Where(folder => folder.ParentFolderId == null);
        }

        var projected = query
            .OrderBy(folder => folder.Name)
            .Select(folder => new FolderListItemDto(folder.Id, folder.Name, folder.Path, folder.ParentFolderId));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<Guid>> CreateFolderAsync(CreateFolderRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        string? parentPath = null;
        if (request.ParentFolderId.HasValue)
        {
            var parent = await _dbContext.FileFolders.FirstOrDefaultAsync(f => f.Id == request.ParentFolderId.Value, cancellationToken);
            if (parent is null)
            {
                return Result.Failure<Guid>(Error.NotFound("Admin.Files.FolderNotFound", "Parent folder was not found."));
            }

            parentPath = parent.Path;
        }

        var folder = FileFolder.Create(tenantId, request.Name, userId, _dateTimeProvider.UtcNow, request.ParentFolderId, parentPath);
        await _dbContext.FileFolders.AddAsync(folder, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(folder.Id);
    }

    public async Task<Result> DeleteFolderAsync(Guid folderId, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var folder = await _dbContext.FileFolders.FirstOrDefaultAsync(f => f.Id == folderId, cancellationToken);
        if (folder is null)
        {
            return Result.Failure(Error.NotFound("Admin.Files.FolderNotFound", "Folder was not found."));
        }

        folder.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> GrantFileAccessAsync(Guid fileId, GrantFileAccessRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        if (!await _dbContext.StoredFiles.AnyAsync(file => file.Id == fileId, cancellationToken))
        {
            return Result.Failure(Error.NotFound("Admin.Files.NotFound", "File was not found."));
        }

        var grant = FileAccessGrant.Create(
            tenantId, fileId, request.Permission, userId, _dateTimeProvider.UtcNow, request.UserId, request.RoleId);
        await _dbContext.FileAccessGrants.AddAsync(grant, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private bool TryGetTenant(out Guid tenantId)
    {
        if (_tenantContext.HasTenant && _tenantContext.TenantId.HasValue)
        {
            tenantId = _tenantContext.TenantId.Value;
            return true;
        }

        tenantId = Guid.Empty;
        return false;
    }

    private bool TryGetActor(out Guid tenantId, out Guid userId, out Error error)
    {
        if (!_tenantContext.HasTenant || !_tenantContext.TenantId.HasValue)
        {
            tenantId = Guid.Empty;
            userId = Guid.Empty;
            error = Error.Validation("Admin.TenantRequired", "Tenant context is required.");
            return false;
        }

        if (!_currentUserContext.UserId.HasValue)
        {
            tenantId = Guid.Empty;
            userId = Guid.Empty;
            error = Error.Forbidden("Admin.Forbidden", "Authenticated user is required.");
            return false;
        }

        tenantId = _tenantContext.TenantId.Value;
        userId = _currentUserContext.UserId.Value;
        error = Error.None;
        return true;
    }
}
