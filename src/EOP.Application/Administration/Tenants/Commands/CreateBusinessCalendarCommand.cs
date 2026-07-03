using EOP.Application.Administration.Tenants.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Tenants.Commands;

public sealed record CreateBusinessCalendarCommand(string Name, string TimeZone, bool IsDefault) : IRequest<Result<Guid>>;

public sealed class CreateBusinessCalendarCommandValidator : AbstractValidator<CreateBusinessCalendarCommand>
{
    public CreateBusinessCalendarCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty();
    }
}

public sealed class CreateBusinessCalendarCommandHandler : IRequestHandler<CreateBusinessCalendarCommand, Result<Guid>>
{
    private readonly ITenantAdministrationService _service;
    public CreateBusinessCalendarCommandHandler(ITenantAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateBusinessCalendarCommand request, CancellationToken ct) =>
        _service.CreateBusinessCalendarAsync(new CreateBusinessCalendarRequest(request.Name, request.TimeZone, request.IsDefault), ct);
}
