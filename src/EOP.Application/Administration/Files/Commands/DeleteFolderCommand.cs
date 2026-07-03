using EOP.Application.Administration.Files.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Files.Commands;

public sealed record DeleteFolderCommand(Guid FolderId) : IRequest<Result>;

public sealed class DeleteFolderCommandValidator : AbstractValidator<DeleteFolderCommand>
{
    public DeleteFolderCommandValidator()
    {
        RuleFor(c => c.FolderId).NotEmpty();
    }
}

public sealed class DeleteFolderCommandHandler : IRequestHandler<DeleteFolderCommand, Result>
{
    private readonly IFileAdministrationService _service;
    public DeleteFolderCommandHandler(IFileAdministrationService service) => _service = service;
    public Task<Result> Handle(DeleteFolderCommand request, CancellationToken ct) =>
        _service.DeleteFolderAsync(request.FolderId, ct);
}
