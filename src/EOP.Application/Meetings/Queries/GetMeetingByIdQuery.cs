using EOP.Application.Meetings.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.Queries;

public sealed record GetMeetingByIdQuery(Guid MeetingId) : IRequest<Result<MeetingDetailDto>>;

public sealed class GetMeetingByIdQueryValidator : AbstractValidator<GetMeetingByIdQuery>
{
    public GetMeetingByIdQueryValidator() => RuleFor(q => q.MeetingId).NotEmpty();
}

public sealed class GetMeetingByIdQueryHandler : IRequestHandler<GetMeetingByIdQuery, Result<MeetingDetailDto>>
{
    private readonly IMeetingService _service;

    public GetMeetingByIdQueryHandler(IMeetingService service) => _service = service;

    public Task<Result<MeetingDetailDto>> Handle(GetMeetingByIdQuery request, CancellationToken cancellationToken) =>
        _service.GetMeetingByIdAsync(request.MeetingId, cancellationToken);
}
