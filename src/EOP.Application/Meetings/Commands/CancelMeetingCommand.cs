using EOP.Application.Meetings.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.Commands;

public sealed record CancelMeetingCommand(Guid MeetingId, string? Reason) : IRequest<Result>;

public sealed class CancelMeetingCommandValidator : AbstractValidator<CancelMeetingCommand>
{
    public CancelMeetingCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.Reason).MaximumLength(1000);
    }
}

public sealed class CancelMeetingCommandHandler : IRequestHandler<CancelMeetingCommand, Result>
{
    private readonly IMeetingService _service;

    public CancelMeetingCommandHandler(IMeetingService service) => _service = service;

    public Task<Result> Handle(CancelMeetingCommand request, CancellationToken cancellationToken) =>
        _service.CancelMeetingAsync(request.MeetingId, new CancelMeetingRequest(request.Reason), cancellationToken);
}
