using EOP.Application.Administration.Settings.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Settings.Commands;

public sealed record DeleteSettingCommand(Guid SettingId) : IRequest<Result>;

public sealed class DeleteSettingCommandValidator : AbstractValidator<DeleteSettingCommand>
{
    public DeleteSettingCommandValidator()
    {
        RuleFor(c => c.SettingId).NotEmpty();
    }
}

public sealed class DeleteSettingCommandHandler : IRequestHandler<DeleteSettingCommand, Result>
{
    private readonly ISettingsAdministrationService _service;
    public DeleteSettingCommandHandler(ISettingsAdministrationService service) => _service = service;
    public Task<Result> Handle(DeleteSettingCommand request, CancellationToken ct) =>
        _service.DeleteSettingAsync(request.SettingId, ct);
}
