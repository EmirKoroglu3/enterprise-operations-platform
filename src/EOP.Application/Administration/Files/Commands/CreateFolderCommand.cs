using EOP.Application.Administration.Files.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Files.Commands;

public sealed record CreateFolderCommand(string Name, Guid? ParentFolderId) : IRequest<Result<Guid>>;

public sealed class CreateFolderCommandValidator : AbstractValidator<CreateFolderCommand>
{
    public CreateFolderCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty();
    }
}

public sealed class CreateFolderCommandHandler : IRequestHandler<CreateFolderCommand, Result<Guid>>
{
    private readonly IFileAdministrationService _service;
    public CreateFolderCommandHandler(IFileAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateFolderCommand request, CancellationToken ct) =>
        _service.CreateFolderAsync(new CreateFolderRequest(request.Name, request.ParentFolderId), ct);
}
