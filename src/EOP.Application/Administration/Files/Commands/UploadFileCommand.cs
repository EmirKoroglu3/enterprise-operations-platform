using EOP.Application.Administration.Files.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Files.Commands;

public sealed record UploadFileCommand(
    string FileName,
    string ContentType,
    Stream Content,
    Guid? FolderId = null) : IRequest<Result<Guid>>;

public sealed class UploadFileCommandValidator : AbstractValidator<UploadFileCommand>
{
    private const long MaxUploadSizeBytes = 52_428_800L;

    public UploadFileCommandValidator()
    {
        RuleFor(command => command.FileName).NotEmpty().MaximumLength(260);
        RuleFor(command => command.ContentType).NotEmpty().MaximumLength(128);
        RuleFor(command => command.Content)
            .NotNull()
            .Must(content => content is null || !content.CanSeek || content.Length <= MaxUploadSizeBytes)
            .WithMessage("File exceeds maximum upload size (50 MB).");
    }
}

public sealed class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, Result<Guid>>
{
    private readonly IFileAdministrationService _service;

    public UploadFileCommandHandler(IFileAdministrationService service) => _service = service;

    public Task<Result<Guid>> Handle(UploadFileCommand request, CancellationToken cancellationToken) =>
        _service.UploadFileAsync(
            new UploadFileRequest(request.FileName, request.ContentType, request.Content, request.FolderId),
            cancellationToken);
}
