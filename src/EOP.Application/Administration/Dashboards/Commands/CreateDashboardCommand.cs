using EOP.Application.Administration.Dashboards.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Dashboards.Commands;

public sealed record CreateDashboardCommand(Guid UserId, string Name, bool IsDefault, string? LayoutJson) : IRequest<Result<Guid>>;

public sealed class CreateDashboardCommandValidator : AbstractValidator<CreateDashboardCommand>
{
    public CreateDashboardCommandValidator()
    {
        RuleFor(c => c.UserId).NotEmpty(); RuleFor(c => c.Name).NotEmpty();
    }
}

public sealed class CreateDashboardCommandHandler : IRequestHandler<CreateDashboardCommand, Result<Guid>>
{
    private readonly IDashboardAdministrationService _service;
    public CreateDashboardCommandHandler(IDashboardAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateDashboardCommand request, CancellationToken ct) =>
        _service.CreateDashboardAsync(new CreateDashboardRequest(request.UserId, request.Name, request.IsDefault, request.LayoutJson), ct);
}
