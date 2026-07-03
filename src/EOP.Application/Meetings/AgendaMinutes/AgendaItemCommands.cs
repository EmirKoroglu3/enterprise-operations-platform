using EOP.Application.Meetings.AgendaMinutes.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.AgendaMinutes;

public sealed record GetAgendaItemsQuery(Guid MeetingId) : IRequest<Result<IReadOnlyList<AgendaItemDto>>>;

public sealed class GetAgendaItemsQueryValidator : AbstractValidator<GetAgendaItemsQuery>
{
    public GetAgendaItemsQueryValidator() => RuleFor(q => q.MeetingId).NotEmpty();
}

public sealed class GetAgendaItemsQueryHandler : IRequestHandler<GetAgendaItemsQuery, Result<IReadOnlyList<AgendaItemDto>>>
{
    private readonly IAgendaMinutesService _service;
    public GetAgendaItemsQueryHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<IReadOnlyList<AgendaItemDto>>> Handle(GetAgendaItemsQuery request, CancellationToken ct) =>
        _service.GetAgendaItemsAsync(request.MeetingId, ct);
}

public sealed record GetAgendaItemByIdQuery(Guid MeetingId, Guid ItemId) : IRequest<Result<AgendaItemDto>>;

public sealed class GetAgendaItemByIdQueryValidator : AbstractValidator<GetAgendaItemByIdQuery>
{
    public GetAgendaItemByIdQueryValidator()
    {
        RuleFor(q => q.MeetingId).NotEmpty();
        RuleFor(q => q.ItemId).NotEmpty();
    }
}

public sealed class GetAgendaItemByIdQueryHandler : IRequestHandler<GetAgendaItemByIdQuery, Result<AgendaItemDto>>
{
    private readonly IAgendaMinutesService _service;
    public GetAgendaItemByIdQueryHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<AgendaItemDto>> Handle(GetAgendaItemByIdQuery request, CancellationToken ct) =>
        _service.GetAgendaItemByIdAsync(request.MeetingId, request.ItemId, ct);
}

public sealed record CreateAgendaItemCommand(
    Guid MeetingId,
    string Title,
    int OrderIndex,
    string? Notes = null,
    int EstimatedDurationMinutes = 15,
    Guid? ParentAgendaItemId = null,
    Guid? DepartmentId = null,
    Guid? CategoryId = null,
    bool IsPrivate = false,
    IReadOnlyList<Guid>? TagIds = null,
    IReadOnlyList<Guid>? PrivateViewerUserIds = null) : IRequest<Result<Guid>>;

public sealed class CreateAgendaItemCommandValidator : AbstractValidator<CreateAgendaItemCommand>
{
    public CreateAgendaItemCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.Title).NotEmpty().MaximumLength(300);
        RuleFor(c => c.Notes).MaximumLength(4000).When(c => c.Notes is not null);
        RuleFor(c => c.OrderIndex).GreaterThanOrEqualTo(0);
        RuleFor(c => c.EstimatedDurationMinutes).GreaterThan(0).LessThanOrEqualTo(480);
    }
}

public sealed class CreateAgendaItemCommandHandler : IRequestHandler<CreateAgendaItemCommand, Result<Guid>>
{
    private readonly IAgendaMinutesService _service;
    public CreateAgendaItemCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateAgendaItemCommand request, CancellationToken ct) =>
        _service.CreateAgendaItemAsync(
            request.MeetingId,
            new CreateAgendaItemRequest(
                request.Title,
                request.OrderIndex,
                request.Notes,
                request.EstimatedDurationMinutes,
                request.ParentAgendaItemId,
                request.DepartmentId,
                request.CategoryId,
                request.IsPrivate,
                request.TagIds,
                request.PrivateViewerUserIds),
            ct);
}

public sealed record UpdateAgendaItemCommand(
    Guid MeetingId,
    Guid ItemId,
    string Title,
    string? Notes,
    int EstimatedDurationMinutes,
    Guid OwnerUserId,
    Guid? DepartmentId,
    Guid? CategoryId,
    bool IsPrivate,
    IReadOnlyList<Guid>? TagIds = null,
    IReadOnlyList<Guid>? PrivateViewerUserIds = null) : IRequest<Result>;

public sealed class UpdateAgendaItemCommandValidator : AbstractValidator<UpdateAgendaItemCommand>
{
    public UpdateAgendaItemCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.ItemId).NotEmpty();
        RuleFor(c => c.Title).NotEmpty().MaximumLength(300);
        RuleFor(c => c.Notes).MaximumLength(4000).When(c => c.Notes is not null);
        RuleFor(c => c.EstimatedDurationMinutes).GreaterThan(0).LessThanOrEqualTo(480);
        RuleFor(c => c.OwnerUserId).NotEmpty();
    }
}

public sealed class UpdateAgendaItemCommandHandler : IRequestHandler<UpdateAgendaItemCommand, Result>
{
    private readonly IAgendaMinutesService _service;
    public UpdateAgendaItemCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result> Handle(UpdateAgendaItemCommand request, CancellationToken ct) =>
        _service.UpdateAgendaItemAsync(
            request.MeetingId,
            request.ItemId,
            new UpdateAgendaItemRequest(
                request.Title,
                request.Notes,
                request.EstimatedDurationMinutes,
                request.OwnerUserId,
                request.DepartmentId,
                request.CategoryId,
                request.IsPrivate,
                request.TagIds,
                request.PrivateViewerUserIds),
            ct);
}

public sealed record DeleteAgendaItemCommand(Guid MeetingId, Guid ItemId) : IRequest<Result>;

public sealed class DeleteAgendaItemCommandValidator : AbstractValidator<DeleteAgendaItemCommand>
{
    public DeleteAgendaItemCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.ItemId).NotEmpty();
    }
}

public sealed class DeleteAgendaItemCommandHandler : IRequestHandler<DeleteAgendaItemCommand, Result>
{
    private readonly IAgendaMinutesService _service;
    public DeleteAgendaItemCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result> Handle(DeleteAgendaItemCommand request, CancellationToken ct) =>
        _service.DeleteAgendaItemAsync(request.MeetingId, request.ItemId, ct);
}

public sealed record ReorderAgendaItemsCommand(
    Guid MeetingId,
    IReadOnlyList<AgendaItemOrderEntry> Items) : IRequest<Result>;

public sealed class ReorderAgendaItemsCommandValidator : AbstractValidator<ReorderAgendaItemsCommand>
{
    public ReorderAgendaItemsCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.Items).NotEmpty();
        RuleForEach(c => c.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.AgendaItemId).NotEmpty();
            item.RuleFor(i => i.OrderIndex).GreaterThanOrEqualTo(0);
        });
    }
}

public sealed class ReorderAgendaItemsCommandHandler : IRequestHandler<ReorderAgendaItemsCommand, Result>
{
    private readonly IAgendaMinutesService _service;
    public ReorderAgendaItemsCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result> Handle(ReorderAgendaItemsCommand request, CancellationToken ct) =>
        _service.ReorderAgendaItemsAsync(
            request.MeetingId,
            new ReorderAgendaItemsRequest(request.Items),
            ct);
}

public sealed record StartAgendaItemCommand(Guid MeetingId, Guid ItemId) : IRequest<Result>;

public sealed class StartAgendaItemCommandValidator : AbstractValidator<StartAgendaItemCommand>
{
    public StartAgendaItemCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.ItemId).NotEmpty();
    }
}

public sealed class StartAgendaItemCommandHandler : IRequestHandler<StartAgendaItemCommand, Result>
{
    private readonly IAgendaMinutesService _service;
    public StartAgendaItemCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result> Handle(StartAgendaItemCommand request, CancellationToken ct) =>
        _service.StartAgendaItemAsync(request.MeetingId, request.ItemId, ct);
}

public sealed record FinishAgendaItemCommand(
    Guid MeetingId,
    Guid ItemId,
    int? ActualDurationMinutes = null) : IRequest<Result>;

public sealed class FinishAgendaItemCommandValidator : AbstractValidator<FinishAgendaItemCommand>
{
    public FinishAgendaItemCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.ItemId).NotEmpty();
        RuleFor(c => c.ActualDurationMinutes)
            .GreaterThan(0)
            .LessThanOrEqualTo(480)
            .When(c => c.ActualDurationMinutes.HasValue);
    }
}

public sealed class FinishAgendaItemCommandHandler : IRequestHandler<FinishAgendaItemCommand, Result>
{
    private readonly IAgendaMinutesService _service;
    public FinishAgendaItemCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result> Handle(FinishAgendaItemCommand request, CancellationToken ct) =>
        _service.FinishAgendaItemAsync(request.MeetingId, request.ItemId, request.ActualDurationMinutes, ct);
}
