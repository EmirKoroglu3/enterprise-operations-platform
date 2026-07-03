using EOP.Api.Authorization;
using EOP.Api.Extensions;
using EOP.Application.Administration.Files.Commands;
using EOP.Application.Administration.Files.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EOP.Api.Controllers.Admin;

[ApiController]
[Authorize]
[Route("api/admin/files")]
public sealed class FilesController : ControllerBase
{
    private readonly IMediator _mediator;
    public FilesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [RequirePermission("admin.files.read")]
    public async Task<IActionResult> GetFiles([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] Guid? folderId = null, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetFilesQuery(pageNumber, pageSize, folderId, search), cancellationToken)).ToActionResult();

    [HttpGet("folders")]
    [RequirePermission("admin.files.read")]
    public async Task<IActionResult> GetFolders([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] Guid? parentFolderId = null, CancellationToken cancellationToken = default)
        => (await _mediator.Send(new GetFoldersQuery(pageNumber, pageSize, parentFolderId), cancellationToken)).ToActionResult();

    [HttpPost("folders")]
    [RequirePermission("admin.files.manage")]
    public async Task<IActionResult> CreateFolder([FromBody] CreateFolderCommand command, CancellationToken cancellationToken)
        => (await _mediator.Send(command, cancellationToken)).ToActionResult();

    [HttpDelete("folders/{folderId:guid}")]
    [RequirePermission("admin.files.manage")]
    public async Task<IActionResult> DeleteFolder(Guid folderId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteFolderCommand(folderId), cancellationToken)).ToActionResult();

    [HttpPost("upload")]
    [RequirePermission("admin.files.manage")]
    public async Task<IActionResult> Upload(IFormFile file, [FromQuery] Guid? folderId, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        var result = await _mediator.Send(new UploadFileCommand(file.FileName, file.ContentType, stream, folderId), cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{fileId:guid}")]
    [RequirePermission("admin.files.read")]
    public async Task<IActionResult> GetFile(Guid fileId, CancellationToken cancellationToken)
        => (await _mediator.Send(new GetFileByIdQuery(fileId), cancellationToken)).ToActionResult();

    [HttpGet("{fileId:guid}/download")]
    [RequirePermission("admin.files.read")]
    public async Task<IActionResult> Download(Guid fileId, [FromQuery] int? version, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DownloadFileQuery(fileId, version), cancellationToken);
        if (result.IsFailure) return result.ToActionResult();
        return File(result.Value.Content, result.Value.ContentType, result.Value.FileName);
    }

    [HttpDelete("{fileId:guid}")]
    [RequirePermission("admin.files.manage")]
    public async Task<IActionResult> DeleteFile(Guid fileId, CancellationToken cancellationToken)
        => (await _mediator.Send(new DeleteFileCommand(fileId), cancellationToken)).ToActionResult();

    [HttpPost("{fileId:guid}/access")]
    [RequirePermission("admin.files.manage")]
    public async Task<IActionResult> GrantAccess(Guid fileId, [FromBody] GrantAccessBody body, CancellationToken cancellationToken)
        => (await _mediator.Send(new GrantFileAccessCommand(fileId, body.UserId, body.RoleId, body.Permission), cancellationToken)).ToActionResult();

    public sealed record GrantAccessBody(Guid? UserId, Guid? RoleId, string Permission);
}
