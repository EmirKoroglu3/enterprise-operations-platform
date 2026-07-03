using EOP.Application.Meetings.AgendaMinutes.Models;
using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.AgendaMinutes;

public sealed record CreatePendingDecisionCommand(
    Guid MeetingId,
    string Title,
    string? Description = null,
    Guid? MinutesSectionId = null,
    Guid? DiscussionItemId = null) : IRequest<Result<Guid>>;

public sealed class CreatePendingDecisionCommandValidator : AbstractValidator<CreatePendingDecisionCommand>
{
    public CreatePendingDecisionCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.Title).NotEmpty().MaximumLength(300);
        RuleFor(c => c.Description).MaximumLength(4000).When(c => c.Description is not null);
    }
}

public sealed class CreatePendingDecisionCommandHandler : IRequestHandler<CreatePendingDecisionCommand, Result<Guid>>
{
    private readonly IAgendaMinutesService _service;
    public CreatePendingDecisionCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<Guid>> Handle(CreatePendingDecisionCommand request, CancellationToken ct) =>
        _service.CreatePendingDecisionAsync(
            request.MeetingId,
            new CreatePendingDecisionRequest(
                request.Title,
                request.Description,
                request.MinutesSectionId,
                request.DiscussionItemId),
            ct);
}

public sealed record GetPendingDecisionsQuery(Guid MeetingId) : IRequest<Result<IReadOnlyList<PendingDecisionDto>>>;

public sealed class GetPendingDecisionsQueryValidator : AbstractValidator<GetPendingDecisionsQuery>
{
    public GetPendingDecisionsQueryValidator() => RuleFor(q => q.MeetingId).NotEmpty();
}

public sealed class GetPendingDecisionsQueryHandler : IRequestHandler<GetPendingDecisionsQuery, Result<IReadOnlyList<PendingDecisionDto>>>
{
    private readonly IAgendaMinutesService _service;
    public GetPendingDecisionsQueryHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<IReadOnlyList<PendingDecisionDto>>> Handle(GetPendingDecisionsQuery request, CancellationToken ct) =>
        _service.GetPendingDecisionsAsync(request.MeetingId, ct);
}

public sealed record CreatePendingActionItemCommand(
    Guid MeetingId,
    string Title,
    string? Description = null,
    Guid? ResponsibleUserId = null,
    DateTimeOffset? DueDate = null,
    MeetingPriority Priority = MeetingPriority.Medium,
    Guid? MinutesSectionId = null) : IRequest<Result<Guid>>;

public sealed class CreatePendingActionItemCommandValidator : AbstractValidator<CreatePendingActionItemCommand>
{
    public CreatePendingActionItemCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.Title).NotEmpty().MaximumLength(300);
        RuleFor(c => c.Description).MaximumLength(4000).When(c => c.Description is not null);
    }
}

public sealed class CreatePendingActionItemCommandHandler : IRequestHandler<CreatePendingActionItemCommand, Result<Guid>>
{
    private readonly IAgendaMinutesService _service;
    public CreatePendingActionItemCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<Guid>> Handle(CreatePendingActionItemCommand request, CancellationToken ct) =>
        _service.CreatePendingActionItemAsync(
            request.MeetingId,
            new CreatePendingActionItemRequest(
                request.Title,
                request.Description,
                request.ResponsibleUserId,
                request.DueDate,
                request.Priority,
                request.MinutesSectionId),
            ct);
}

public sealed record GetPendingActionItemsQuery(Guid MeetingId) : IRequest<Result<IReadOnlyList<PendingActionItemDto>>>;

public sealed class GetPendingActionItemsQueryValidator : AbstractValidator<GetPendingActionItemsQuery>
{
    public GetPendingActionItemsQueryValidator() => RuleFor(q => q.MeetingId).NotEmpty();
}

public sealed class GetPendingActionItemsQueryHandler : IRequestHandler<GetPendingActionItemsQuery, Result<IReadOnlyList<PendingActionItemDto>>>
{
    private readonly IAgendaMinutesService _service;
    public GetPendingActionItemsQueryHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<IReadOnlyList<PendingActionItemDto>>> Handle(GetPendingActionItemsQuery request, CancellationToken ct) =>
        _service.GetPendingActionItemsAsync(request.MeetingId, ct);
}
