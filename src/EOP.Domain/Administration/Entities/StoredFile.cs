using EOP.Domain.Administration.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Administration.Entities;

public class StoredFile : TenantEntity
{
    private readonly List<FileVersion> _versions = [];

    private StoredFile()
    {
    }

    public Guid? FolderId { get; private set; }

    public string FileName { get; private set; } = string.Empty;

    public string ContentType { get; private set; } = string.Empty;

    public long SizeInBytes { get; private set; }

    public string StorageKey { get; private set; } = string.Empty;

    public int CurrentVersion { get; private set; } = 1;

    public IReadOnlyCollection<FileVersion> Versions => _versions.AsReadOnly();

    public static StoredFile Create(
        Guid tenantId,
        string fileName,
        string contentType,
        long sizeInBytes,
        string storageKey,
        Guid createdById,
        DateTimeOffset createdAt,
        Guid? folderId = null)
    {
        if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(storageKey))
        {
            throw new DomainException("File name and storage key are required.");
        }

        var file = new StoredFile
        {
            Id = Guid.NewGuid(),
            FolderId = folderId,
            FileName = fileName.Trim(),
            ContentType = contentType.Trim(),
            SizeInBytes = sizeInBytes,
            StorageKey = storageKey.Trim(),
            CurrentVersion = 1
        };

        file.AssignTenant(tenantId);
        file.MarkAsCreated(createdById, createdAt);
        file._versions.Add(FileVersion.Create(file.Id, tenantId, 1, storageKey, sizeInBytes, createdById, createdAt));

        return file;
    }

    public FileVersion AddVersion(
        string storageKey,
        long sizeInBytes,
        Guid userId,
        DateTimeOffset timestamp,
        bool isMajorVersion = false,
        string? comment = null)
    {
        var current = Versions.OrderByDescending(v => v.VersionNumber).FirstOrDefault();
        var major = current?.MajorVersion ?? 1;
        var minor = current?.MinorVersion ?? 0;

        if (isMajorVersion)
        {
            major++;
            minor = 0;
        }
        else
        {
            minor++;
        }

        CurrentVersion++;
        var version = FileVersion.Create(
            Id, TenantId, CurrentVersion, storageKey, sizeInBytes, userId, timestamp,
            major, minor, isMajorVersion, comment);
        _versions.Add(version);
        StorageKey = storageKey;
        SizeInBytes = sizeInBytes;
        MarkAsUpdated(userId, timestamp);
        return version;
    }
}

public class FileFolder : TenantEntity
{
    private FileFolder()
    {
    }

    public Guid? ParentFolderId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Path { get; private set; } = string.Empty;

    public static FileFolder Create(
        Guid tenantId,
        string name,
        Guid createdById,
        DateTimeOffset createdAt,
        Guid? parentFolderId = null,
        string? parentPath = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Folder name is required.");
        }

        var normalizedName = name.Trim();
        var folder = new FileFolder
        {
            Id = Guid.NewGuid(),
            ParentFolderId = parentFolderId,
            Name = normalizedName,
            Path = string.IsNullOrWhiteSpace(parentPath) ? $"/{normalizedName}" : $"{parentPath}/{normalizedName}"
        };

        folder.AssignTenant(tenantId);
        folder.MarkAsCreated(createdById, createdAt);

        return folder;
    }
}

public class FileVersion : BaseEntity
{
    private FileVersion()
    {
    }

    public Guid StoredFileId { get; private set; }

    public Guid TenantId { get; private set; }

    public int VersionNumber { get; private set; }

    public int MajorVersion { get; private set; } = 1;

    public int MinorVersion { get; private set; }

    public bool IsMajorVersion { get; private set; } = true;

    public string? Comment { get; private set; }

    public string StorageKey { get; private set; } = string.Empty;

    public long SizeInBytes { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public static FileVersion Create(
        Guid storedFileId,
        Guid tenantId,
        int versionNumber,
        string storageKey,
        long sizeInBytes,
        Guid createdByUserId,
        DateTimeOffset createdAt,
        int majorVersion = 1,
        int minorVersion = 0,
        bool isMajorVersion = true,
        string? comment = null)
    {
        return new FileVersion
        {
            Id = Guid.NewGuid(),
            StoredFileId = storedFileId,
            TenantId = tenantId,
            VersionNumber = versionNumber,
            MajorVersion = majorVersion,
            MinorVersion = minorVersion,
            IsMajorVersion = isMajorVersion,
            Comment = comment?.Trim(),
            StorageKey = storageKey,
            SizeInBytes = sizeInBytes,
            CreatedByUserId = createdByUserId,
            CreatedAt = createdAt
        };
    }

    public string VersionLabel => $"{MajorVersion}.{MinorVersion}";
}

public class FileAccessGrant : TenantEntity
{
    private FileAccessGrant()
    {
    }

    public Guid StoredFileId { get; private set; }

    public Guid? UserId { get; private set; }

    public Guid? RoleId { get; private set; }

    public string Permission { get; private set; } = "read";

    public static FileAccessGrant Create(
        Guid tenantId,
        Guid storedFileId,
        string permission,
        Guid createdById,
        DateTimeOffset createdAt,
        Guid? userId = null,
        Guid? roleId = null)
    {
        var grant = new FileAccessGrant
        {
            Id = Guid.NewGuid(),
            StoredFileId = storedFileId,
            UserId = userId,
            RoleId = roleId,
            Permission = permission.Trim().ToLowerInvariant()
        };

        grant.AssignTenant(tenantId);
        grant.MarkAsCreated(createdById, createdAt);

        return grant;
    }
}
