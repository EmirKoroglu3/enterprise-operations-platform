using EOP.Application.Meetings.Models;
using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.Commands;

public sealed record CreateMeetingCommand(
    string Title,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    string? Description = null,
    Guid? DepartmentId = null,
    Guid? CompanyId = null,
    Guid? MeetingTypeId = null,
    Guid? CategoryId = null,
    Guid? TemplateId = null,
    MeetingFormat Format = MeetingFormat.Online,
    MeetingScope Scope = MeetingScope.Internal,
    MeetingPriority Priority = MeetingPriority.Medium,
    Guid? MeetingRoomId = null,
    int? Capacity = null,
    string? OnlineMeetingUrl = null,
    string TimeZone = "UTC",
    IReadOnlyList<Guid>? LabelIds = null) : IRequest<Result<Guid>>;

public sealed class CreateMeetingCommandValidator : AbstractValidator<CreateMeetingCommand>
{
    public CreateMeetingCommandValidator()
    {
        RuleFor(c => c.Title).NotEmpty().MaximumLength(300);
        RuleFor(c => c.EndAt).GreaterThan(c => c.StartAt);
        RuleFor(c => c.TimeZone).NotEmpty();
    }
}

public sealed class CreateMeetingCommandHandler : IRequestHandler<CreateMeetingCommand, Result<Guid>>
{
    private readonly IMeetingService _service;

    public CreateMeetingCommandHandler(IMeetingService service) => _service = service;

    public Task<Result<Guid>> Handle(CreateMeetingCommand request, CancellationToken cancellationToken) =>
        _service.CreateMeetingAsync(
            new CreateMeetingRequest(
                request.Title,
                request.StartAt,
                request.EndAt,
                request.Description,
                request.DepartmentId,
                request.CompanyId,
                request.MeetingTypeId,
                request.CategoryId,
                request.TemplateId,
                request.Format,
                request.Scope,
                request.Priority,
                request.MeetingRoomId,
                request.Capacity,
                request.OnlineMeetingUrl,
                request.TimeZone,
                request.LabelIds),
            cancellationToken);
}
