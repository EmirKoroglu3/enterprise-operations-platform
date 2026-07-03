using EOP.Application.Documents.Models;
using EOP.BuildingBlocks.Documents;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Documents;

// Categories

public sealed record CreateDocumentCategoryCommand(CreateDocumentCategoryRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateDocumentCategoryCommandValidator : AbstractValidator<CreateDocumentCategoryCommand>
{
    public CreateDocumentCategoryCommandValidator()
    {
        RuleFor(x => x.Request.Code).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreateDocumentCategoryCommandHandler : IRequestHandler<CreateDocumentCategoryCommand, Result<Guid>>
{
    private readonly IDocumentService _service;
    public CreateDocumentCategoryCommandHandler(IDocumentService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateDocumentCategoryCommand request, CancellationToken ct) =>
        _service.CreateCategoryAsync(request.Request, ct);
}

public sealed record UpdateDocumentCategoryCommand(Guid CategoryId, UpdateDocumentCategoryRequest Request) : IRequest<Result>;

public sealed class UpdateDocumentCategoryCommandValidator : AbstractValidator<UpdateDocumentCategoryCommand>
{
    public UpdateDocumentCategoryCommandValidator()
    {
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class UpdateDocumentCategoryCommandHandler : IRequestHandler<UpdateDocumentCategoryCommand, Result>
{
    private readonly IDocumentService _service;
    public UpdateDocumentCategoryCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(UpdateDocumentCategoryCommand request, CancellationToken ct) =>
        _service.UpdateCategoryAsync(request.CategoryId, request.Request, ct);
}

public sealed record DeleteDocumentCategoryCommand(Guid CategoryId) : IRequest<Result>;

public sealed class DeleteDocumentCategoryCommandValidator : AbstractValidator<DeleteDocumentCategoryCommand>
{
    public DeleteDocumentCategoryCommandValidator() => RuleFor(x => x.CategoryId).NotEmpty();
}

public sealed class DeleteDocumentCategoryCommandHandler : IRequestHandler<DeleteDocumentCategoryCommand, Result>
{
    private readonly IDocumentService _service;
    public DeleteDocumentCategoryCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(DeleteDocumentCategoryCommand request, CancellationToken ct) =>
        _service.DeleteCategoryAsync(request.CategoryId, ct);
}

// Types

public sealed record CreateDocumentTypeCommand(CreateDocumentTypeRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateDocumentTypeCommandValidator : AbstractValidator<CreateDocumentTypeCommand>
{
    public CreateDocumentTypeCommandValidator()
    {
        RuleFor(x => x.Request.Code).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreateDocumentTypeCommandHandler : IRequestHandler<CreateDocumentTypeCommand, Result<Guid>>
{
    private readonly IDocumentService _service;
    public CreateDocumentTypeCommandHandler(IDocumentService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateDocumentTypeCommand request, CancellationToken ct) =>
        _service.CreateTypeAsync(request.Request, ct);
}

public sealed record UpdateDocumentTypeCommand(Guid TypeId, UpdateDocumentTypeRequest Request) : IRequest<Result>;

public sealed class UpdateDocumentTypeCommandValidator : AbstractValidator<UpdateDocumentTypeCommand>
{
    public UpdateDocumentTypeCommandValidator()
    {
        RuleFor(x => x.TypeId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class UpdateDocumentTypeCommandHandler : IRequestHandler<UpdateDocumentTypeCommand, Result>
{
    private readonly IDocumentService _service;
    public UpdateDocumentTypeCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(UpdateDocumentTypeCommand request, CancellationToken ct) =>
        _service.UpdateTypeAsync(request.TypeId, request.Request, ct);
}

public sealed record DeleteDocumentTypeCommand(Guid TypeId) : IRequest<Result>;

public sealed class DeleteDocumentTypeCommandValidator : AbstractValidator<DeleteDocumentTypeCommand>
{
    public DeleteDocumentTypeCommandValidator() => RuleFor(x => x.TypeId).NotEmpty();
}

public sealed class DeleteDocumentTypeCommandHandler : IRequestHandler<DeleteDocumentTypeCommand, Result>
{
    private readonly IDocumentService _service;
    public DeleteDocumentTypeCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(DeleteDocumentTypeCommand request, CancellationToken ct) =>
        _service.DeleteTypeAsync(request.TypeId, ct);
}

// Templates

public sealed record CreateDocumentTemplateCommand(CreateDocumentTemplateRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateDocumentTemplateCommandValidator : AbstractValidator<CreateDocumentTemplateCommand>
{
    public CreateDocumentTemplateCommandValidator()
    {
        RuleFor(x => x.Request.Code).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class CreateDocumentTemplateCommandHandler : IRequestHandler<CreateDocumentTemplateCommand, Result<Guid>>
{
    private readonly IDocumentService _service;
    public CreateDocumentTemplateCommandHandler(IDocumentService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateDocumentTemplateCommand request, CancellationToken ct) =>
        _service.CreateTemplateAsync(request.Request, ct);
}

public sealed record UpdateDocumentTemplateCommand(Guid TemplateId, UpdateDocumentTemplateRequest Request) : IRequest<Result>;

public sealed class UpdateDocumentTemplateCommandValidator : AbstractValidator<UpdateDocumentTemplateCommand>
{
    public UpdateDocumentTemplateCommandValidator()
    {
        RuleFor(x => x.TemplateId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class UpdateDocumentTemplateCommandHandler : IRequestHandler<UpdateDocumentTemplateCommand, Result>
{
    private readonly IDocumentService _service;
    public UpdateDocumentTemplateCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(UpdateDocumentTemplateCommand request, CancellationToken ct) =>
        _service.UpdateTemplateAsync(request.TemplateId, request.Request, ct);
}

public sealed record DeleteDocumentTemplateCommand(Guid TemplateId) : IRequest<Result>;

public sealed class DeleteDocumentTemplateCommandValidator : AbstractValidator<DeleteDocumentTemplateCommand>
{
    public DeleteDocumentTemplateCommandValidator() => RuleFor(x => x.TemplateId).NotEmpty();
}

public sealed class DeleteDocumentTemplateCommandHandler : IRequestHandler<DeleteDocumentTemplateCommand, Result>
{
    private readonly IDocumentService _service;
    public DeleteDocumentTemplateCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(DeleteDocumentTemplateCommand request, CancellationToken ct) =>
        _service.DeleteTemplateAsync(request.TemplateId, ct);
}

// Tags

public sealed record CreateDocumentTagCommand(CreateDocumentTagRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateDocumentTagCommandValidator : AbstractValidator<CreateDocumentTagCommand>
{
    public CreateDocumentTagCommandValidator() => RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(100);
}

public sealed class CreateDocumentTagCommandHandler : IRequestHandler<CreateDocumentTagCommand, Result<Guid>>
{
    private readonly IDocumentService _service;
    public CreateDocumentTagCommandHandler(IDocumentService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateDocumentTagCommand request, CancellationToken ct) =>
        _service.CreateTagAsync(request.Request, ct);
}

public sealed record DeleteDocumentTagCommand(Guid TagId) : IRequest<Result>;

public sealed class DeleteDocumentTagCommandValidator : AbstractValidator<DeleteDocumentTagCommand>
{
    public DeleteDocumentTagCommandValidator() => RuleFor(x => x.TagId).NotEmpty();
}

public sealed class DeleteDocumentTagCommandHandler : IRequestHandler<DeleteDocumentTagCommand, Result>
{
    private readonly IDocumentService _service;
    public DeleteDocumentTagCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(DeleteDocumentTagCommand request, CancellationToken ct) =>
        _service.DeleteTagAsync(request.TagId, ct);
}

// Documents

public sealed record UploadDocumentCommand(UploadDocumentRequest Request) : IRequest<Result<Guid>>;

public sealed class UploadDocumentCommandValidator : AbstractValidator<UploadDocumentCommand>
{
    private const long MaxUploadSizeBytes = 52_428_800L;

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "application/pdf",
        "application/msword",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        "application/vnd.ms-excel",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "application/vnd.ms-powerpoint",
        "application/vnd.openxmlformats-officedocument.presentationml.presentation",
        "text/plain",
        "text/csv",
        "image/png",
        "image/jpeg",
        "image/gif",
        "image/webp",
        "application/zip",
    };

    public UploadDocumentCommandValidator()
    {
        RuleFor(x => x.Request.FileName).NotEmpty().MaximumLength(260);
        RuleFor(x => x.Request.ContentType)
            .NotEmpty()
            .MaximumLength(128)
            .Must(type => AllowedContentTypes.Contains(type))
            .WithMessage("Content type is not allowed.");
        RuleFor(x => x.Request.Content)
            .NotNull()
            .Must(content => content is null || !content.CanSeek || content.Length <= MaxUploadSizeBytes)
            .WithMessage("File exceeds maximum upload size (50 MB).");
    }
}

public sealed class UploadDocumentCommandHandler : IRequestHandler<UploadDocumentCommand, Result<Guid>>
{
    private readonly IDocumentService _service;
    public UploadDocumentCommandHandler(IDocumentService service) => _service = service;
    public Task<Result<Guid>> Handle(UploadDocumentCommand request, CancellationToken ct) =>
        _service.UploadDocumentAsync(request.Request, ct);
}

public sealed record UpdateDocumentMetadataCommand(Guid DocumentId, UpdateDocumentMetadataRequest Request) : IRequest<Result>;

public sealed class UpdateDocumentMetadataCommandValidator : AbstractValidator<UpdateDocumentMetadataCommand>
{
    public UpdateDocumentMetadataCommandValidator() => RuleFor(x => x.DocumentId).NotEmpty();
}

public sealed class UpdateDocumentMetadataCommandHandler : IRequestHandler<UpdateDocumentMetadataCommand, Result>
{
    private readonly IDocumentService _service;
    public UpdateDocumentMetadataCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(UpdateDocumentMetadataCommand request, CancellationToken ct) =>
        _service.UpdateDocumentMetadataAsync(request.DocumentId, request.Request, ct);
}

public sealed record DeleteDocumentCommand(Guid DocumentId) : IRequest<Result>;

public sealed class DeleteDocumentCommandValidator : AbstractValidator<DeleteDocumentCommand>
{
    public DeleteDocumentCommandValidator() => RuleFor(x => x.DocumentId).NotEmpty();
}

public sealed class DeleteDocumentCommandHandler : IRequestHandler<DeleteDocumentCommand, Result>
{
    private readonly IDocumentService _service;
    public DeleteDocumentCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(DeleteDocumentCommand request, CancellationToken ct) =>
        _service.DeleteDocumentAsync(request.DocumentId, ct);
}

public sealed record UploadDocumentVersionCommand(Guid DocumentId, UploadDocumentVersionRequest Request) : IRequest<Result<int>>;

public sealed class UploadDocumentVersionCommandValidator : AbstractValidator<UploadDocumentVersionCommand>
{
    public UploadDocumentVersionCommandValidator()
    {
        RuleFor(x => x.DocumentId).NotEmpty();
        RuleFor(x => x.Request.FileName).NotEmpty().MaximumLength(260);
        RuleFor(x => x.Request.ContentType).NotEmpty().MaximumLength(128);
    }
}

public sealed class UploadDocumentVersionCommandHandler : IRequestHandler<UploadDocumentVersionCommand, Result<int>>
{
    private readonly IDocumentService _service;
    public UploadDocumentVersionCommandHandler(IDocumentService service) => _service = service;
    public Task<Result<int>> Handle(UploadDocumentVersionCommand request, CancellationToken ct) =>
        _service.UploadVersionAsync(request.DocumentId, request.Request, ct);
}

public sealed record RestoreDocumentVersionCommand(Guid DocumentId, RestoreDocumentVersionRequest Request) : IRequest<Result<int>>;

public sealed class RestoreDocumentVersionCommandValidator : AbstractValidator<RestoreDocumentVersionCommand>
{
    public RestoreDocumentVersionCommandValidator()
    {
        RuleFor(x => x.DocumentId).NotEmpty();
        RuleFor(x => x.Request.VersionNumber).GreaterThan(0);
    }
}

public sealed class RestoreDocumentVersionCommandHandler : IRequestHandler<RestoreDocumentVersionCommand, Result<int>>
{
    private readonly IDocumentService _service;
    public RestoreDocumentVersionCommandHandler(IDocumentService service) => _service = service;
    public Task<Result<int>> Handle(RestoreDocumentVersionCommand request, CancellationToken ct) =>
        _service.RestoreVersionAsync(request.DocumentId, request.Request, ct);
}

// Folders

public sealed record CreateDocumentFolderCommand(CreateDocumentFolderRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateDocumentFolderCommandValidator : AbstractValidator<CreateDocumentFolderCommand>
{
    public CreateDocumentFolderCommandValidator() => RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
}

public sealed class CreateDocumentFolderCommandHandler : IRequestHandler<CreateDocumentFolderCommand, Result<Guid>>
{
    private readonly IDocumentService _service;
    public CreateDocumentFolderCommandHandler(IDocumentService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateDocumentFolderCommand request, CancellationToken ct) =>
        _service.CreateFolderAsync(request.Request, ct);
}

public sealed record UpdateDocumentFolderCommand(Guid FolderId, UpdateDocumentFolderRequest Request) : IRequest<Result>;

public sealed class UpdateDocumentFolderCommandValidator : AbstractValidator<UpdateDocumentFolderCommand>
{
    public UpdateDocumentFolderCommandValidator()
    {
        RuleFor(x => x.FolderId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class UpdateDocumentFolderCommandHandler : IRequestHandler<UpdateDocumentFolderCommand, Result>
{
    private readonly IDocumentService _service;
    public UpdateDocumentFolderCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(UpdateDocumentFolderCommand request, CancellationToken ct) =>
        _service.UpdateFolderAsync(request.FolderId, request.Request, ct);
}

public sealed record DeleteDocumentFolderCommand(Guid FolderId) : IRequest<Result>;

public sealed class DeleteDocumentFolderCommandValidator : AbstractValidator<DeleteDocumentFolderCommand>
{
    public DeleteDocumentFolderCommandValidator() => RuleFor(x => x.FolderId).NotEmpty();
}

public sealed class DeleteDocumentFolderCommandHandler : IRequestHandler<DeleteDocumentFolderCommand, Result>
{
    private readonly IDocumentService _service;
    public DeleteDocumentFolderCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(DeleteDocumentFolderCommand request, CancellationToken ct) =>
        _service.DeleteFolderAsync(request.FolderId, ct);
}

// Checkout

public sealed record CheckOutDocumentCommand(Guid DocumentId) : IRequest<Result>;

public sealed class CheckOutDocumentCommandValidator : AbstractValidator<CheckOutDocumentCommand>
{
    public CheckOutDocumentCommandValidator() => RuleFor(x => x.DocumentId).NotEmpty();
}

public sealed class CheckOutDocumentCommandHandler : IRequestHandler<CheckOutDocumentCommand, Result>
{
    private readonly IDocumentService _service;
    public CheckOutDocumentCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(CheckOutDocumentCommand request, CancellationToken ct) =>
        _service.CheckOutDocumentAsync(request.DocumentId, ct);
}

public sealed record CheckInDocumentCommand(Guid DocumentId) : IRequest<Result>;

public sealed class CheckInDocumentCommandValidator : AbstractValidator<CheckInDocumentCommand>
{
    public CheckInDocumentCommandValidator() => RuleFor(x => x.DocumentId).NotEmpty();
}

public sealed class CheckInDocumentCommandHandler : IRequestHandler<CheckInDocumentCommand, Result>
{
    private readonly IDocumentService _service;
    public CheckInDocumentCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(CheckInDocumentCommand request, CancellationToken ct) =>
        _service.CheckInDocumentAsync(request.DocumentId, ct);
}

public sealed record LockDocumentCommand(Guid DocumentId, LockDocumentRequest Request) : IRequest<Result>;

public sealed class LockDocumentCommandValidator : AbstractValidator<LockDocumentCommand>
{
    public LockDocumentCommandValidator() => RuleFor(x => x.DocumentId).NotEmpty();
}

public sealed class LockDocumentCommandHandler : IRequestHandler<LockDocumentCommand, Result>
{
    private readonly IDocumentService _service;
    public LockDocumentCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(LockDocumentCommand request, CancellationToken ct) =>
        _service.LockDocumentAsync(request.DocumentId, request.Request, ct);
}

public sealed record UnlockDocumentCommand(Guid DocumentId) : IRequest<Result>;

public sealed class UnlockDocumentCommandValidator : AbstractValidator<UnlockDocumentCommand>
{
    public UnlockDocumentCommandValidator() => RuleFor(x => x.DocumentId).NotEmpty();
}

public sealed class UnlockDocumentCommandHandler : IRequestHandler<UnlockDocumentCommand, Result>
{
    private readonly IDocumentService _service;
    public UnlockDocumentCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(UnlockDocumentCommand request, CancellationToken ct) =>
        _service.UnlockDocumentAsync(request.DocumentId, ct);
}

// Favorites

public sealed record AddDocumentFavoriteCommand(Guid DocumentId) : IRequest<Result>;

public sealed class AddDocumentFavoriteCommandValidator : AbstractValidator<AddDocumentFavoriteCommand>
{
    public AddDocumentFavoriteCommandValidator() => RuleFor(x => x.DocumentId).NotEmpty();
}

public sealed class AddDocumentFavoriteCommandHandler : IRequestHandler<AddDocumentFavoriteCommand, Result>
{
    private readonly IDocumentService _service;
    public AddDocumentFavoriteCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(AddDocumentFavoriteCommand request, CancellationToken ct) =>
        _service.AddFavoriteAsync(request.DocumentId, ct);
}

public sealed record RemoveDocumentFavoriteCommand(Guid DocumentId) : IRequest<Result>;

public sealed class RemoveDocumentFavoriteCommandValidator : AbstractValidator<RemoveDocumentFavoriteCommand>
{
    public RemoveDocumentFavoriteCommandValidator() => RuleFor(x => x.DocumentId).NotEmpty();
}

public sealed class RemoveDocumentFavoriteCommandHandler : IRequestHandler<RemoveDocumentFavoriteCommand, Result>
{
    private readonly IDocumentService _service;
    public RemoveDocumentFavoriteCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(RemoveDocumentFavoriteCommand request, CancellationToken ct) =>
        _service.RemoveFavoriteAsync(request.DocumentId, ct);
}

// Sharing

public sealed record ShareDocumentInternalCommand(Guid DocumentId, ShareDocumentInternalRequest Request) : IRequest<Result<Guid>>;

public sealed class ShareDocumentInternalCommandValidator : AbstractValidator<ShareDocumentInternalCommand>
{
    public ShareDocumentInternalCommandValidator()
    {
        RuleFor(x => x.DocumentId).NotEmpty();
        RuleFor(x => x.Request.SharedWithUserId).NotEmpty();
    }
}

public sealed class ShareDocumentInternalCommandHandler : IRequestHandler<ShareDocumentInternalCommand, Result<Guid>>
{
    private readonly IDocumentService _service;
    public ShareDocumentInternalCommandHandler(IDocumentService service) => _service = service;
    public Task<Result<Guid>> Handle(ShareDocumentInternalCommand request, CancellationToken ct) =>
        _service.ShareInternalAsync(request.DocumentId, request.Request, ct);
}

public sealed record CreateTemporaryShareLinkCommand(Guid DocumentId, CreateTemporaryShareLinkRequest Request) : IRequest<Result<DocumentShareLinkDto>>;

public sealed class CreateTemporaryShareLinkCommandValidator : AbstractValidator<CreateTemporaryShareLinkCommand>
{
    public CreateTemporaryShareLinkCommandValidator()
    {
        RuleFor(x => x.DocumentId).NotEmpty();
        RuleFor(x => x.Request.ExpiresAt).GreaterThan(DateTimeOffset.UtcNow);
    }
}

public sealed class CreateTemporaryShareLinkCommandHandler : IRequestHandler<CreateTemporaryShareLinkCommand, Result<DocumentShareLinkDto>>
{
    private readonly IDocumentService _service;
    public CreateTemporaryShareLinkCommandHandler(IDocumentService service) => _service = service;
    public Task<Result<DocumentShareLinkDto>> Handle(CreateTemporaryShareLinkCommand request, CancellationToken ct) =>
        _service.CreateTemporaryShareLinkAsync(request.DocumentId, request.Request, ct);
}

public sealed record RevokeShareLinkCommand(Guid ShareLinkId) : IRequest<Result>;

public sealed class RevokeShareLinkCommandValidator : AbstractValidator<RevokeShareLinkCommand>
{
    public RevokeShareLinkCommandValidator() => RuleFor(x => x.ShareLinkId).NotEmpty();
}

public sealed class RevokeShareLinkCommandHandler : IRequestHandler<RevokeShareLinkCommand, Result>
{
    private readonly IDocumentService _service;
    public RevokeShareLinkCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(RevokeShareLinkCommand request, CancellationToken ct) =>
        _service.RevokeShareLinkAsync(request.ShareLinkId, ct);
}

// Permissions

public sealed record GrantDocumentUserPermissionCommand(Guid DocumentId, GrantDocumentUserPermissionRequest Request) : IRequest<Result<Guid>>;

public sealed class GrantDocumentUserPermissionCommandValidator : AbstractValidator<GrantDocumentUserPermissionCommand>
{
    public GrantDocumentUserPermissionCommandValidator()
    {
        RuleFor(x => x.DocumentId).NotEmpty();
        RuleFor(x => x.Request.UserId).NotEmpty();
        RuleFor(x => x.Request.Permission).NotEmpty().MaximumLength(32);
    }
}

public sealed class GrantDocumentUserPermissionCommandHandler : IRequestHandler<GrantDocumentUserPermissionCommand, Result<Guid>>
{
    private readonly IDocumentService _service;
    public GrantDocumentUserPermissionCommandHandler(IDocumentService service) => _service = service;
    public Task<Result<Guid>> Handle(GrantDocumentUserPermissionCommand request, CancellationToken ct) =>
        _service.GrantUserPermissionAsync(request.DocumentId, request.Request, ct);
}

public sealed record GrantDocumentRolePermissionCommand(Guid DocumentId, GrantDocumentRolePermissionRequest Request) : IRequest<Result<Guid>>;

public sealed class GrantDocumentRolePermissionCommandValidator : AbstractValidator<GrantDocumentRolePermissionCommand>
{
    public GrantDocumentRolePermissionCommandValidator()
    {
        RuleFor(x => x.DocumentId).NotEmpty();
        RuleFor(x => x.Request.RoleId).NotEmpty();
        RuleFor(x => x.Request.Permission).NotEmpty().MaximumLength(32);
    }
}

public sealed class GrantDocumentRolePermissionCommandHandler : IRequestHandler<GrantDocumentRolePermissionCommand, Result<Guid>>
{
    private readonly IDocumentService _service;
    public GrantDocumentRolePermissionCommandHandler(IDocumentService service) => _service = service;
    public Task<Result<Guid>> Handle(GrantDocumentRolePermissionCommand request, CancellationToken ct) =>
        _service.GrantRolePermissionAsync(request.DocumentId, request.Request, ct);
}

public sealed record RevokeDocumentPermissionCommand(Guid GrantId) : IRequest<Result>;

public sealed class RevokeDocumentPermissionCommandValidator : AbstractValidator<RevokeDocumentPermissionCommand>
{
    public RevokeDocumentPermissionCommandValidator() => RuleFor(x => x.GrantId).NotEmpty();
}

public sealed class RevokeDocumentPermissionCommandHandler : IRequestHandler<RevokeDocumentPermissionCommand, Result>
{
    private readonly IDocumentService _service;
    public RevokeDocumentPermissionCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(RevokeDocumentPermissionCommand request, CancellationToken ct) =>
        _service.RevokePermissionAsync(request.GrantId, ct);
}

public sealed record GrantDocumentDepartmentPermissionCommand(
    Guid DocumentId, GrantDocumentDepartmentPermissionRequest Request) : IRequest<Result<Guid>>;

public sealed class GrantDocumentDepartmentPermissionCommandValidator : AbstractValidator<GrantDocumentDepartmentPermissionCommand>
{
    public GrantDocumentDepartmentPermissionCommandValidator()
    {
        RuleFor(x => x.DocumentId).NotEmpty();
        RuleFor(x => x.Request.DepartmentId).NotEmpty();
    }
}

public sealed class GrantDocumentDepartmentPermissionCommandHandler
    : IRequestHandler<GrantDocumentDepartmentPermissionCommand, Result<Guid>>
{
    private readonly IDocumentService _service;
    public GrantDocumentDepartmentPermissionCommandHandler(IDocumentService service) => _service = service;
    public Task<Result<Guid>> Handle(GrantDocumentDepartmentPermissionCommand request, CancellationToken ct) =>
        _service.GrantDepartmentPermissionAsync(request.DocumentId, request.Request, ct);
}

public sealed record RevokeDocumentDepartmentGrantCommand(Guid GrantId) : IRequest<Result>;

public sealed class RevokeDocumentDepartmentGrantCommandValidator : AbstractValidator<RevokeDocumentDepartmentGrantCommand>
{
    public RevokeDocumentDepartmentGrantCommandValidator() => RuleFor(x => x.GrantId).NotEmpty();
}

public sealed class RevokeDocumentDepartmentGrantCommandHandler : IRequestHandler<RevokeDocumentDepartmentGrantCommand, Result>
{
    private readonly IDocumentService _service;
    public RevokeDocumentDepartmentGrantCommandHandler(IDocumentService service) => _service = service;
    public Task<Result> Handle(RevokeDocumentDepartmentGrantCommand request, CancellationToken ct) =>
        _service.RevokeDepartmentGrantAsync(request.GrantId, ct);
}
