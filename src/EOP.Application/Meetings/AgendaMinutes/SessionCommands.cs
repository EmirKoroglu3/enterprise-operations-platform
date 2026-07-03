using EOP.Application.Meetings.AgendaMinutes.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.AgendaMinutes;

public sealed record GetSessionQuery(Guid MeetingId) : IRequest<Result<MeetingSessionDto>>;

public sealed class GetSessionQueryValidator : AbstractValidator<GetSessionQuery>
{
    public GetSessionQueryValidator() => RuleFor(q => q.MeetingId).NotEmpty();
}

public sealed class GetSessionQueryHandler : IRequestHandler<GetSessionQuery, Result<MeetingSessionDto>>
{
    private readonly IAgendaMinutesService _service;
    public GetSessionQueryHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<MeetingSessionDto>> Handle(GetSessionQuery request, CancellationToken ct) =>
        _service.GetSessionAsync(request.MeetingId, ct);
}

public sealed record StartSessionCommand(Guid MeetingId) : IRequest<Result<Guid>>;

public sealed class StartSessionCommandValidator : AbstractValidator<StartSessionCommand>
{
    public StartSessionCommandValidator() => RuleFor(c => c.MeetingId).NotEmpty();
}

public sealed class StartSessionCommandHandler : IRequestHandler<StartSessionCommand, Result<Guid>>
{
    private readonly IAgendaMinutesService _service;
    public StartSessionCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<Guid>> Handle(StartSessionCommand request, CancellationToken ct) =>
        _service.StartSessionAsync(request.MeetingId, ct);
}

public sealed record PauseSessionCommand(Guid MeetingId) : IRequest<Result>;

public sealed class PauseSessionCommandValidator : AbstractValidator<PauseSessionCommand>
{
    public PauseSessionCommandValidator() => RuleFor(c => c.MeetingId).NotEmpty();
}

public sealed class PauseSessionCommandHandler : IRequestHandler<PauseSessionCommand, Result>
{
    private readonly IAgendaMinutesService _service;
    public PauseSessionCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result> Handle(PauseSessionCommand request, CancellationToken ct) =>
        _service.PauseSessionAsync(request.MeetingId, ct);
}

public sealed record ResumeSessionCommand(Guid MeetingId) : IRequest<Result>;

public sealed class ResumeSessionCommandValidator : AbstractValidator<ResumeSessionCommand>
{
    public ResumeSessionCommandValidator() => RuleFor(c => c.MeetingId).NotEmpty();
}

public sealed class ResumeSessionCommandHandler : IRequestHandler<ResumeSessionCommand, Result>
{
    private readonly IAgendaMinutesService _service;
    public ResumeSessionCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result> Handle(ResumeSessionCommand request, CancellationToken ct) =>
        _service.ResumeSessionAsync(request.MeetingId, ct);
}

public sealed record FinishSessionCommand(Guid MeetingId) : IRequest<Result>;

public sealed class FinishSessionCommandValidator : AbstractValidator<FinishSessionCommand>
{
    public FinishSessionCommandValidator() => RuleFor(c => c.MeetingId).NotEmpty();
}

public sealed class FinishSessionCommandHandler : IRequestHandler<FinishSessionCommand, Result>
{
    private readonly IAgendaMinutesService _service;
    public FinishSessionCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result> Handle(FinishSessionCommand request, CancellationToken ct) =>
        _service.FinishSessionAsync(request.MeetingId, ct);
}
