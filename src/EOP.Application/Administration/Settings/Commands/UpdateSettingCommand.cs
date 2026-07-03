using EOP.Application.Administration.Settings.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Settings.Commands;

public sealed record UpdateSettingCommand(Guid SettingId, string Value) : IRequest<Result>;

public sealed class UpdateSettingCommandValidator : AbstractValidator<UpdateSettingCommand>
{
    public UpdateSettingCommandValidator()
    {
        RuleFor(c => c.SettingId).NotEmpty();
    }
}

public sealed class UpdateSettingCommandHandler : IRequestHandler<UpdateSettingCommand, Result>
{
    private readonly ISettingsAdministrationService _service;
    public UpdateSettingCommandHandler(ISettingsAdministrationService service) => _service = service;
    public Task<Result> Handle(UpdateSettingCommand request, CancellationToken ct) =>
        _service.UpdateSettingAsync(request.SettingId, new UpdateSettingRequest(request.Value), ct);
}
