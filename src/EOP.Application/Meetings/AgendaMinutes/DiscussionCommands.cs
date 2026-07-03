using EOP.Application.Meetings.AgendaMinutes.Models;
using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.AgendaMinutes;

public sealed record GetDiscussionsQuery(Guid MeetingId) : IRequest<Result<IReadOnlyList<DiscussionItemDto>>>;

public sealed class GetDiscussionsQueryValidator : AbstractValidator<GetDiscussionsQuery>
{
    public GetDiscussionsQueryValidator() => RuleFor(q => q.MeetingId).NotEmpty();
}

public sealed class GetDiscussionsQueryHandler : IRequestHandler<GetDiscussionsQuery, Result<IReadOnlyList<DiscussionItemDto>>>
{
    private readonly IAgendaMinutesService _service;
    public GetDiscussionsQueryHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<IReadOnlyList<DiscussionItemDto>>> Handle(GetDiscussionsQuery request, CancellationToken ct) =>
        _service.GetDiscussionsAsync(request.MeetingId, ct);
}

public sealed record CreateDiscussionCommand(
    Guid MeetingId,
    string Title,
    string? Summary = null,
    Guid? AgendaItemId = null,
    IReadOnlyList<Guid>? ParticipantUserIds = null) : IRequest<Result<Guid>>;

public sealed class CreateDiscussionCommandValidator : AbstractValidator<CreateDiscussionCommand>
{
    public CreateDiscussionCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.Title).NotEmpty().MaximumLength(300);
        RuleFor(c => c.Summary).MaximumLength(4000).When(c => c.Summary is not null);
    }
}

public sealed class CreateDiscussionCommandHandler : IRequestHandler<CreateDiscussionCommand, Result<Guid>>
{
    private readonly IAgendaMinutesService _service;
    public CreateDiscussionCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateDiscussionCommand request, CancellationToken ct) =>
        _service.CreateDiscussionAsync(
            request.MeetingId,
            new CreateDiscussionRequest(
                request.Title,
                request.Summary,
                request.AgendaItemId,
                request.ParticipantUserIds),
            ct);
}

public sealed record UpdateDiscussionCommand(
    Guid MeetingId,
    Guid DiscussionId,
    string Title,
    string? Summary,
    DiscussionStatus Status) : IRequest<Result>;

public sealed class UpdateDiscussionCommandValidator : AbstractValidator<UpdateDiscussionCommand>
{
    public UpdateDiscussionCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.DiscussionId).NotEmpty();
        RuleFor(c => c.Title).NotEmpty().MaximumLength(300);
        RuleFor(c => c.Summary).MaximumLength(4000).When(c => c.Summary is not null);
    }
}

public sealed class UpdateDiscussionCommandHandler : IRequestHandler<UpdateDiscussionCommand, Result>
{
    private readonly IAgendaMinutesService _service;
    public UpdateDiscussionCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result> Handle(UpdateDiscussionCommand request, CancellationToken ct) =>
        _service.UpdateDiscussionAsync(
            request.MeetingId,
            request.DiscussionId,
            new UpdateDiscussionRequest(request.Title, request.Summary, request.Status),
            ct);
}
