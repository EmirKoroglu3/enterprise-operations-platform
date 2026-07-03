using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record UpdateBranchCommand(Guid Id, string Name, string? Address) : IRequest<Result>;

public sealed class UpdateBranchCommandValidator : AbstractValidator<UpdateBranchCommand>
{
    public UpdateBranchCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
    }
}

public sealed class UpdateBranchCommandHandler : IRequestHandler<UpdateBranchCommand, Result>
{
    private readonly IOrganizationAdministrationService _service;
    public UpdateBranchCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result> Handle(UpdateBranchCommand request, CancellationToken ct) =>
        _service.UpdateBranchAsync(request.Id, new UpdateBranchRequest(request.Name, request.Address), ct);
}
