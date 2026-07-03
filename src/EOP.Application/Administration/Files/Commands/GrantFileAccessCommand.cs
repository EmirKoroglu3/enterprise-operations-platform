using EOP.Application.Administration.Files.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Files.Commands;

public sealed record GrantFileAccessCommand(Guid FileId, Guid? UserId, Guid? RoleId, string Permission) : IRequest<Result>;

public sealed class GrantFileAccessCommandValidator : AbstractValidator<GrantFileAccessCommand>
{
    public GrantFileAccessCommandValidator()
    {
        RuleFor(c => c.FileId).NotEmpty(); RuleFor(c => c.Permission).NotEmpty();
    }
}

public sealed class GrantFileAccessCommandHandler : IRequestHandler<GrantFileAccessCommand, Result>
{
    private readonly IFileAdministrationService _service;
    public GrantFileAccessCommandHandler(IFileAdministrationService service) => _service = service;
    public Task<Result> Handle(GrantFileAccessCommand request, CancellationToken ct) =>
        _service.GrantFileAccessAsync(request.FileId, new GrantFileAccessRequest(request.UserId, request.RoleId, request.Permission), ct);
}
