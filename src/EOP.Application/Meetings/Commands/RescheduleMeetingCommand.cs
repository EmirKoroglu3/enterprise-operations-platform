using EOP.Application.Meetings.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.Commands;

public sealed record RescheduleMeetingCommand(
    Guid MeetingId,
    DateTimeOffset NewStartAt,
    DateTimeOffset NewEndAt) : IRequest<Result<Guid>>;

public sealed class RescheduleMeetingCommandValidator : AbstractValidator<RescheduleMeetingCommand>
{
    public RescheduleMeetingCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.NewEndAt).GreaterThan(c => c.NewStartAt);
    }
}

public sealed class RescheduleMeetingCommandHandler : IRequestHandler<RescheduleMeetingCommand, Result<Guid>>
{
    private readonly IMeetingService _service;

    public RescheduleMeetingCommandHandler(IMeetingService service) => _service = service;

    public Task<Result<Guid>> Handle(RescheduleMeetingCommand request, CancellationToken cancellationToken) =>
        _service.RescheduleMeetingAsync(
            request.MeetingId,
            new RescheduleMeetingRequest(request.NewStartAt, request.NewEndAt),
            cancellationToken);
}
