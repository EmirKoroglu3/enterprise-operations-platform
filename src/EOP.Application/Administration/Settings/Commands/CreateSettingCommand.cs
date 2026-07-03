using EOP.Application.Administration.Settings.Models;
using EOP.Domain.Administration.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Settings.Commands;

public sealed record CreateSettingCommand(SettingCategory Category, string Key, string Value) : IRequest<Result<Guid>>;

public sealed class CreateSettingCommandValidator : AbstractValidator<CreateSettingCommand>
{
    public CreateSettingCommandValidator()
    {
        RuleFor(c => c.Key).NotEmpty();
    }
}

public sealed class CreateSettingCommandHandler : IRequestHandler<CreateSettingCommand, Result<Guid>>
{
    private readonly ISettingsAdministrationService _service;
    public CreateSettingCommandHandler(ISettingsAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateSettingCommand request, CancellationToken ct) =>
        _service.CreateSettingAsync(new CreateSettingRequest(request.Category, request.Key, request.Value), ct);
}
