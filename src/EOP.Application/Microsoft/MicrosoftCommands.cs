using EOP.Application.Microsoft.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Microsoft;

public sealed record UpsertMicrosoftTenantConfigCommand(UpsertMicrosoftTenantConfigRequest Request) : IRequest<Result<Guid>>;

public sealed class UpsertMicrosoftTenantConfigCommandValidator : AbstractValidator<UpsertMicrosoftTenantConfigCommand>
{
    public UpsertMicrosoftTenantConfigCommandValidator()
    {
        RuleFor(x => x.Request.MicrosoftTenantId).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.ClientId).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.RedirectUri).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Request.GraphScopes).NotEmpty().MaximumLength(2000);
    }
}

public sealed class UpsertMicrosoftTenantConfigCommandHandler : IRequestHandler<UpsertMicrosoftTenantConfigCommand, Result<Guid>>
{
    private readonly IMicrosoft365Service _service;
    public UpsertMicrosoftTenantConfigCommandHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result<Guid>> Handle(UpsertMicrosoftTenantConfigCommand request, CancellationToken ct) =>
        _service.UpsertTenantConfigAsync(request.Request, ct);
}

public sealed record CompleteMicrosoftConnectionCommand(MicrosoftConnectCallbackRequest Request) : IRequest<Result<MicrosoftUserConnectionDto>>;

public sealed class CompleteMicrosoftConnectionCommandValidator : AbstractValidator<CompleteMicrosoftConnectionCommand>
{
    public CompleteMicrosoftConnectionCommandValidator()
    {
        RuleFor(x => x.Request.Code).NotEmpty();
        RuleFor(x => x.Request.State).NotEmpty();
    }
}

public sealed class CompleteMicrosoftConnectionCommandHandler : IRequestHandler<CompleteMicrosoftConnectionCommand, Result<MicrosoftUserConnectionDto>>
{
    private readonly IMicrosoft365Service _service;
    public CompleteMicrosoftConnectionCommandHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result<MicrosoftUserConnectionDto>> Handle(CompleteMicrosoftConnectionCommand request, CancellationToken ct) =>
        _service.CompleteConnectionAsync(request.Request, ct);
}

public sealed record DisconnectMicrosoftConnectionCommand(Guid ConnectionId) : IRequest<Result>;

public sealed class DisconnectMicrosoftConnectionCommandValidator : AbstractValidator<DisconnectMicrosoftConnectionCommand>
{
    public DisconnectMicrosoftConnectionCommandValidator() => RuleFor(x => x.ConnectionId).NotEmpty();
}

public sealed class DisconnectMicrosoftConnectionCommandHandler : IRequestHandler<DisconnectMicrosoftConnectionCommand, Result>
{
    private readonly IMicrosoft365Service _service;
    public DisconnectMicrosoftConnectionCommandHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result> Handle(DisconnectMicrosoftConnectionCommand request, CancellationToken ct) =>
        _service.DisconnectAsync(request.ConnectionId, ct);
}

public sealed record RefreshMicrosoftConnectionCommand(Guid ConnectionId) : IRequest<Result<MicrosoftUserConnectionDto>>;

public sealed class RefreshMicrosoftConnectionCommandValidator : AbstractValidator<RefreshMicrosoftConnectionCommand>
{
    public RefreshMicrosoftConnectionCommandValidator() => RuleFor(x => x.ConnectionId).NotEmpty();
}

public sealed class RefreshMicrosoftConnectionCommandHandler : IRequestHandler<RefreshMicrosoftConnectionCommand, Result<MicrosoftUserConnectionDto>>
{
    private readonly IMicrosoft365Service _service;
    public RefreshMicrosoftConnectionCommandHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result<MicrosoftUserConnectionDto>> Handle(RefreshMicrosoftConnectionCommand request, CancellationToken ct) =>
        _service.RefreshConnectionAsync(request.ConnectionId, ct);
}

public sealed record SetDefaultMicrosoftConnectionCommand(Guid ConnectionId) : IRequest<Result>;

public sealed class SetDefaultMicrosoftConnectionCommandValidator : AbstractValidator<SetDefaultMicrosoftConnectionCommand>
{
    public SetDefaultMicrosoftConnectionCommandValidator() => RuleFor(x => x.ConnectionId).NotEmpty();
}

public sealed class SetDefaultMicrosoftConnectionCommandHandler : IRequestHandler<SetDefaultMicrosoftConnectionCommand, Result>
{
    private readonly IMicrosoft365Service _service;
    public SetDefaultMicrosoftConnectionCommandHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result> Handle(SetDefaultMicrosoftConnectionCommand request, CancellationToken ct) =>
        _service.SetDefaultConnectionAsync(request.ConnectionId, ct);
}

public sealed record TriggerMicrosoftSyncCommand(TriggerMicrosoftSyncRequest Request) : IRequest<Result<Guid>>;

public sealed class TriggerMicrosoftSyncCommandValidator : AbstractValidator<TriggerMicrosoftSyncCommand>
{
    public TriggerMicrosoftSyncCommandValidator() => RuleFor(x => x.Request).NotNull();
}

public sealed class TriggerMicrosoftSyncCommandHandler : IRequestHandler<TriggerMicrosoftSyncCommand, Result<Guid>>
{
    private readonly IMicrosoft365Service _service;
    public TriggerMicrosoftSyncCommandHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result<Guid>> Handle(TriggerMicrosoftSyncCommand request, CancellationToken ct) =>
        _service.TriggerSyncAsync(request.Request, ct);
}

public sealed record RefreshMicrosoftProviderHealthCommand : IRequest<Result>;

public sealed class RefreshMicrosoftProviderHealthCommandHandler : IRequestHandler<RefreshMicrosoftProviderHealthCommand, Result>
{
    private readonly IMicrosoft365Service _service;
    public RefreshMicrosoftProviderHealthCommandHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result> Handle(RefreshMicrosoftProviderHealthCommand request, CancellationToken ct) =>
        _service.RefreshProviderHealthAsync(ct);
}

public sealed record SendTeamsChatMessageCommand(SendTeamsChatMessageRequest Request) : IRequest<Result>;

public sealed class SendTeamsChatMessageCommandValidator : AbstractValidator<SendTeamsChatMessageCommand>
{
    public SendTeamsChatMessageCommandValidator()
    {
        RuleFor(x => x.Request.ChatId).NotEmpty();
        RuleFor(x => x.Request.Content).NotEmpty();
    }
}

public sealed class SendTeamsChatMessageCommandHandler : IRequestHandler<SendTeamsChatMessageCommand, Result>
{
    private readonly IMicrosoft365Service _service;
    public SendTeamsChatMessageCommandHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result> Handle(SendTeamsChatMessageCommand request, CancellationToken ct) =>
        _service.SendTeamsChatMessageAsync(request.Request, ct);
}

public sealed record SendTeamsChannelMessageCommand(SendTeamsChannelMessageRequest Request) : IRequest<Result>;

public sealed class SendTeamsChannelMessageCommandValidator : AbstractValidator<SendTeamsChannelMessageCommand>
{
    public SendTeamsChannelMessageCommandValidator()
    {
        RuleFor(x => x.Request.TeamId).NotEmpty();
        RuleFor(x => x.Request.ChannelId).NotEmpty();
        RuleFor(x => x.Request.Content).NotEmpty();
    }
}

public sealed class SendTeamsChannelMessageCommandHandler : IRequestHandler<SendTeamsChannelMessageCommand, Result>
{
    private readonly IMicrosoft365Service _service;
    public SendTeamsChannelMessageCommandHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result> Handle(SendTeamsChannelMessageCommand request, CancellationToken ct) =>
        _service.SendTeamsChannelMessageAsync(request.Request, ct);
}

public sealed record SendTeamsNotificationCommand(SendTeamsNotificationRequest Request) : IRequest<Result>;

public sealed class SendTeamsNotificationCommandHandler : IRequestHandler<SendTeamsNotificationCommand, Result>
{
    private readonly IMicrosoft365Service _service;
    public SendTeamsNotificationCommandHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result> Handle(SendTeamsNotificationCommand request, CancellationToken ct) =>
        _service.SendTeamsNotificationAsync(request.Request, ct);
}

public sealed record SyncMeetingToOutlookCommand(SyncMeetingToOutlookRequest Request) : IRequest<Result<string>>;

public sealed class SyncMeetingToOutlookCommandValidator : AbstractValidator<SyncMeetingToOutlookCommand>
{
    public SyncMeetingToOutlookCommandValidator() => RuleFor(x => x.Request.MeetingId).NotEmpty();
}

public sealed class SyncMeetingToOutlookCommandHandler : IRequestHandler<SyncMeetingToOutlookCommand, Result<string>>
{
    private readonly IMicrosoft365Service _service;
    public SyncMeetingToOutlookCommandHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result<string>> Handle(SyncMeetingToOutlookCommand request, CancellationToken ct) =>
        _service.SyncMeetingToOutlookAsync(request.Request, ct);
}

public sealed record QueueExchangeMailCommand(QueueExchangeMailRequest Request) : IRequest<Result<Guid>>;

public sealed class QueueExchangeMailCommandValidator : AbstractValidator<QueueExchangeMailCommand>
{
    public QueueExchangeMailCommandValidator()
    {
        RuleFor(x => x.Request.ToAddress).NotEmpty().EmailAddress();
        RuleFor(x => x.Request.Subject).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Request.BodyHtml).NotEmpty();
    }
}

public sealed class QueueExchangeMailCommandHandler : IRequestHandler<QueueExchangeMailCommand, Result<Guid>>
{
    private readonly IMicrosoft365Service _service;
    public QueueExchangeMailCommandHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result<Guid>> Handle(QueueExchangeMailCommand request, CancellationToken ct) =>
        _service.QueueMailAsync(request.Request, ct);
}

public sealed record TriggerSharePointSyncCommand(SharePointSyncTriggerRequest Request) : IRequest<Result<Guid>>;

public sealed class TriggerSharePointSyncCommandHandler : IRequestHandler<TriggerSharePointSyncCommand, Result<Guid>>
{
    private readonly IMicrosoft365Service _service;
    public TriggerSharePointSyncCommandHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result<Guid>> Handle(TriggerSharePointSyncCommand request, CancellationToken ct) =>
        _service.TriggerSharePointSyncAsync(request.Request, ct);
}

public sealed record TriggerOneDriveSyncCommand(OneDriveSyncTriggerRequest Request) : IRequest<Result<Guid>>;

public sealed class TriggerOneDriveSyncCommandHandler : IRequestHandler<TriggerOneDriveSyncCommand, Result<Guid>>
{
    private readonly IMicrosoft365Service _service;
    public TriggerOneDriveSyncCommandHandler(IMicrosoft365Service service) => _service = service;
    public Task<Result<Guid>> Handle(TriggerOneDriveSyncCommand request, CancellationToken ct) =>
        _service.TriggerOneDriveSyncAsync(request.Request, ct);
}
