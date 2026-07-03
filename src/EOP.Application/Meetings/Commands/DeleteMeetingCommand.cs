using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.Commands;

public sealed record DeleteMeetingCommand(Guid MeetingId) : IRequest<Result>;

public sealed class DeleteMeetingCommandValidator : AbstractValidator<DeleteMeetingCommand>
{
    public DeleteMeetingCommandValidator() => RuleFor(c => c.MeetingId).NotEmpty();
}

public sealed class DeleteMeetingCommandHandler : IRequestHandler<DeleteMeetingCommand, Result>
{
    private readonly IMeetingService _service;

    public DeleteMeetingCommandHandler(IMeetingService service) => _service = service;

    public Task<Result> Handle(DeleteMeetingCommand request, CancellationToken cancellationToken) =>
        _service.DeleteMeetingAsync(request.MeetingId, cancellationToken);
}
