using EOP.Application.Meetings.Models;
using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.Commands;

public sealed record UpdateMeetingCommand(
    Guid MeetingId,
    string Title,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    string? Description,
    string TimeZone,
    MeetingFormat Format,
    MeetingScope Scope,
    MeetingPriority Priority,
    Guid? MeetingTypeId,
    Guid? CategoryId,
    Guid? MeetingRoomId,
    int? Capacity,
    string? OnlineMeetingUrl,
    Guid? DepartmentId,
    Guid? CompanyId,
    IReadOnlyList<Guid>? LabelIds = null) : IRequest<Result>;

public sealed class UpdateMeetingCommandValidator : AbstractValidator<UpdateMeetingCommand>
{
    public UpdateMeetingCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.Title).NotEmpty().MaximumLength(300);
        RuleFor(c => c.EndAt).GreaterThan(c => c.StartAt);
        RuleFor(c => c.TimeZone).NotEmpty();
    }
}

public sealed class UpdateMeetingCommandHandler : IRequestHandler<UpdateMeetingCommand, Result>
{
    private readonly IMeetingService _service;

    public UpdateMeetingCommandHandler(IMeetingService service) => _service = service;

    public Task<Result> Handle(UpdateMeetingCommand request, CancellationToken cancellationToken) =>
        _service.UpdateMeetingAsync(
            request.MeetingId,
            new UpdateMeetingRequest(
                request.Title,
                request.StartAt,
                request.EndAt,
                request.Description,
                request.TimeZone,
                request.Format,
                request.Scope,
                request.Priority,
                request.MeetingTypeId,
                request.CategoryId,
                request.MeetingRoomId,
                request.Capacity,
                request.OnlineMeetingUrl,
                request.DepartmentId,
                request.CompanyId,
                request.LabelIds),
            cancellationToken);
}
