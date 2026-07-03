using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record UpdatePositionCommand(Guid Id, string Title) : IRequest<Result>;

public sealed class UpdatePositionCommandValidator : AbstractValidator<UpdatePositionCommand>
{
    public UpdatePositionCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.Title).NotEmpty();
    }
}

public sealed class UpdatePositionCommandHandler : IRequestHandler<UpdatePositionCommand, Result>
{
    private readonly IOrganizationAdministrationService _service;
    public UpdatePositionCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result> Handle(UpdatePositionCommand request, CancellationToken ct) =>
        _service.UpdatePositionAsync(request.Id, new UpdatePositionRequest(request.Title), ct);
}
