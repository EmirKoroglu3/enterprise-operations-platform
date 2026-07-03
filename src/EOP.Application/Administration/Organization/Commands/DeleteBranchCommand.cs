using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record DeleteBranchCommand(Guid Id) : IRequest<Result>;

public sealed class DeleteBranchCommandValidator : AbstractValidator<DeleteBranchCommand>
{
    public DeleteBranchCommandValidator() => RuleFor(c => c.Id).NotEmpty();
}

public sealed class DeleteBranchCommandHandler : IRequestHandler<DeleteBranchCommand, Result>
{
    private readonly IOrganizationAdministrationService _service;
    public DeleteBranchCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result> Handle(DeleteBranchCommand request, CancellationToken ct) =>
        _service.DeleteBranchAsync(request.Id, ct);
}
