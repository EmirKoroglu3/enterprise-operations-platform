namespace EOP.BuildingBlocks.Documents;

public enum DocumentPreviewType
{
    Pdf = 0,
    Image = 1,
    Office = 2,
    Unsupported = 99
}

public sealed record DocumentPreviewRequest(
    Guid DocumentId,
    int? VersionNumber = null);

public sealed record DocumentPreviewResult(
    DocumentPreviewType PreviewType,
    string ContentType,
    bool IsSupported,
    string? Message = null);

public interface IDocumentPreviewService
{
    DocumentPreviewType ResolvePreviewType(string contentType, string fileName);

    Task<DocumentPreviewResult> GetPreviewInfoAsync(DocumentPreviewRequest request, CancellationToken cancellationToken = default);
}
