using EOP.Application.Administration.Files.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Files.Commands;

public sealed record DeleteFileCommand(Guid FileId) : IRequest<Result>;

public sealed class DeleteFileCommandValidator : AbstractValidator<DeleteFileCommand>
{
    public DeleteFileCommandValidator()
    {
        RuleFor(c => c.FileId).NotEmpty();
    }
}

public sealed class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand, Result>
{
    private readonly IFileAdministrationService _service;
    public DeleteFileCommandHandler(IFileAdministrationService service) => _service = service;
    public Task<Result> Handle(DeleteFileCommand request, CancellationToken ct) =>
        _service.DeleteFileAsync(request.FileId, ct);
}
