using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.Commands;

public sealed record PublishMeetingCommand(Guid MeetingId) : IRequest<Result>;

public sealed class PublishMeetingCommandValidator : AbstractValidator<PublishMeetingCommand>
{
    public PublishMeetingCommandValidator() => RuleFor(c => c.MeetingId).NotEmpty();
}

public sealed class PublishMeetingCommandHandler : IRequestHandler<PublishMeetingCommand, Result>
{
    private readonly IMeetingService _service;

    public PublishMeetingCommandHandler(IMeetingService service) => _service = service;

    public Task<Result> Handle(PublishMeetingCommand request, CancellationToken cancellationToken) =>
        _service.PublishMeetingAsync(request.MeetingId, cancellationToken);
}
