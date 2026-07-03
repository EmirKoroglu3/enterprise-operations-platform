using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.Attendance;

public sealed record CheckInCommand(Guid MeetingId, Guid ParticipantId) : IRequest<Result<Guid>>;

public sealed class CheckInCommandValidator : AbstractValidator<CheckInCommand>
{
    public CheckInCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.ParticipantId).NotEmpty();
    }
}

public sealed class CheckInCommandHandler : IRequestHandler<CheckInCommand, Result<Guid>>
{
    private readonly IMeetingService _service;
    public CheckInCommandHandler(IMeetingService service) => _service = service;
    public Task<Result<Guid>> Handle(CheckInCommand request, CancellationToken ct) =>
        _service.CheckInAsync(request.MeetingId, request.ParticipantId, ct);
}

public sealed record JoinMeetingCommand(Guid MeetingId, Guid ParticipantId) : IRequest<Result>;

public sealed class JoinMeetingCommandValidator : AbstractValidator<JoinMeetingCommand>
{
    public JoinMeetingCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.ParticipantId).NotEmpty();
    }
}

public sealed class JoinMeetingCommandHandler : IRequestHandler<JoinMeetingCommand, Result>
{
    private readonly IMeetingService _service;
    public JoinMeetingCommandHandler(IMeetingService service) => _service = service;
    public Task<Result> Handle(JoinMeetingCommand request, CancellationToken ct) =>
        _service.JoinMeetingAsync(request.MeetingId, request.ParticipantId, ct);
}

public sealed record LeaveMeetingCommand(Guid MeetingId, Guid ParticipantId) : IRequest<Result>;

public sealed class LeaveMeetingCommandValidator : AbstractValidator<LeaveMeetingCommand>
{
    public LeaveMeetingCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.ParticipantId).NotEmpty();
    }
}

public sealed class LeaveMeetingCommandHandler : IRequestHandler<LeaveMeetingCommand, Result>
{
    private readonly IMeetingService _service;
    public LeaveMeetingCommandHandler(IMeetingService service) => _service = service;
    public Task<Result> Handle(LeaveMeetingCommand request, CancellationToken ct) =>
        _service.LeaveMeetingAsync(request.MeetingId, request.ParticipantId, ct);
}
