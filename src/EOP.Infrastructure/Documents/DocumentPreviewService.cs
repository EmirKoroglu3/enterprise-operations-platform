using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Documents;
using EOP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Documents;

internal sealed class DocumentPreviewService : IDocumentPreviewService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public DocumentPreviewService(ApplicationDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
    }

    public DocumentPreviewType ResolvePreviewType(string contentType, string fileName)
    {
        var normalizedContentType = contentType.Trim().ToLowerInvariant();
        var extension = Path.GetExtension(fileName).Trim('.').ToLowerInvariant();

        if (normalizedContentType.Contains("pdf", StringComparison.Ordinal) || extension == "pdf")
        {
            return DocumentPreviewType.Pdf;
        }

        if (normalizedContentType.StartsWith("image/", StringComparison.Ordinal) ||
            extension is "png" or "jpg" or "jpeg" or "gif" or "webp" or "bmp")
        {
            return DocumentPreviewType.Image;
        }

        if (normalizedContentType.Contains("officedocument", StringComparison.Ordinal) ||
            normalizedContentType.Contains("msword", StringComparison.Ordinal) ||
            normalizedContentType.Contains("ms-excel", StringComparison.Ordinal) ||
            normalizedContentType.Contains("ms-powerpoint", StringComparison.Ordinal) ||
            extension is "doc" or "docx" or "xls" or "xlsx" or "ppt" or "pptx")
        {
            return DocumentPreviewType.Office;
        }

        return DocumentPreviewType.Unsupported;
    }

    public async Task<DocumentPreviewResult> GetPreviewInfoAsync(
        DocumentPreviewRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!_tenantContext.HasTenant || !_tenantContext.TenantId.HasValue)
        {
            return new DocumentPreviewResult(DocumentPreviewType.Unsupported, string.Empty, false, "Tenant context is required.");
        }

        var tenantId = _tenantContext.TenantId.Value;
        var file = await _dbContext.StoredFiles
            .AsNoTracking()
            .Include(f => f.Versions)
            .FirstOrDefaultAsync(f => f.TenantId == tenantId && f.Id == request.DocumentId, cancellationToken);

        if (file is null)
        {
            return new DocumentPreviewResult(DocumentPreviewType.Unsupported, string.Empty, false, "Document was not found.");
        }

        var contentType = file.ContentType;
        if (request.VersionNumber.HasValue)
        {
            var version = file.Versions.FirstOrDefault(v => v.VersionNumber == request.VersionNumber.Value);
            if (version is null)
            {
                return new DocumentPreviewResult(DocumentPreviewType.Unsupported, string.Empty, false, "Version was not found.");
            }
        }

        var previewType = ResolvePreviewType(contentType, file.FileName);
        var isSupported = previewType != DocumentPreviewType.Unsupported;
        var message = previewType switch
        {
            DocumentPreviewType.Pdf => "PDF preview metadata available (rendering not implemented).",
            DocumentPreviewType.Image => "Image preview metadata available (rendering not implemented).",
            DocumentPreviewType.Office => "Office document detected (rendering not implemented).",
            _ => "Preview is not supported for this file type."
        };

        return new DocumentPreviewResult(previewType, contentType, isSupported, message);
    }
}
