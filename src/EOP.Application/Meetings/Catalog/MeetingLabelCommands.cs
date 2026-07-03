using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Meetings.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.Catalog;

public sealed record CreateMeetingLabelCommand(string Name, string Color) : IRequest<Result<Guid>>;

public sealed class CreateMeetingLabelCommandValidator : AbstractValidator<CreateMeetingLabelCommand>
{
    public CreateMeetingLabelCommandValidator() => RuleFor(c => c.Name).NotEmpty();
}

public sealed class CreateMeetingLabelCommandHandler : IRequestHandler<CreateMeetingLabelCommand, Result<Guid>>
{
    private readonly IMeetingService _service;
    public CreateMeetingLabelCommandHandler(IMeetingService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateMeetingLabelCommand request, CancellationToken ct) =>
        _service.CreateMeetingLabelAsync(new CreateMeetingLabelRequest(request.Name, request.Color), ct);
}

public sealed record UpdateMeetingLabelCommand(Guid LabelId, string Name, string Color) : IRequest<Result>;

public sealed class UpdateMeetingLabelCommandValidator : AbstractValidator<UpdateMeetingLabelCommand>
{
    public UpdateMeetingLabelCommandValidator()
    {
        RuleFor(c => c.LabelId).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
    }
}

public sealed class UpdateMeetingLabelCommandHandler : IRequestHandler<UpdateMeetingLabelCommand, Result>
{
    private readonly IMeetingService _service;
    public UpdateMeetingLabelCommandHandler(IMeetingService service) => _service = service;
    public Task<Result> Handle(UpdateMeetingLabelCommand request, CancellationToken ct) =>
        _service.UpdateMeetingLabelAsync(request.LabelId, new UpdateMeetingLabelRequest(request.Name, request.Color), ct);
}

public sealed record DeleteMeetingLabelCommand(Guid LabelId) : IRequest<Result>;

public sealed class DeleteMeetingLabelCommandValidator : AbstractValidator<DeleteMeetingLabelCommand>
{
    public DeleteMeetingLabelCommandValidator() => RuleFor(c => c.LabelId).NotEmpty();
}

public sealed class DeleteMeetingLabelCommandHandler : IRequestHandler<DeleteMeetingLabelCommand, Result>
{
    private readonly IMeetingService _service;
    public DeleteMeetingLabelCommandHandler(IMeetingService service) => _service = service;
    public Task<Result> Handle(DeleteMeetingLabelCommand request, CancellationToken ct) =>
        _service.DeleteMeetingLabelAsync(request.LabelId, ct);
}

public sealed record GetMeetingLabelsQuery(int PageNumber, int PageSize) : IRequest<Result<PaginatedList<MeetingLabelListItemDto>>>;

public sealed class GetMeetingLabelsQueryValidator : AbstractValidator<GetMeetingLabelsQuery>
{
    public GetMeetingLabelsQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0);
        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetMeetingLabelsQueryHandler : IRequestHandler<GetMeetingLabelsQuery, Result<PaginatedList<MeetingLabelListItemDto>>>
{
    private readonly IMeetingService _service;
    public GetMeetingLabelsQueryHandler(IMeetingService service) => _service = service;
    public Task<Result<PaginatedList<MeetingLabelListItemDto>>> Handle(GetMeetingLabelsQuery request, CancellationToken ct) =>
        _service.GetMeetingLabelsAsync(new PaginationRequest(request.PageNumber, request.PageSize), ct);
}

public sealed record GetMeetingLabelByIdQuery(Guid LabelId) : IRequest<Result<MeetingLabelDetailDto>>;

public sealed class GetMeetingLabelByIdQueryValidator : AbstractValidator<GetMeetingLabelByIdQuery>
{
    public GetMeetingLabelByIdQueryValidator() => RuleFor(q => q.LabelId).NotEmpty();
}

public sealed class GetMeetingLabelByIdQueryHandler : IRequestHandler<GetMeetingLabelByIdQuery, Result<MeetingLabelDetailDto>>
{
    private readonly IMeetingService _service;
    public GetMeetingLabelByIdQueryHandler(IMeetingService service) => _service = service;
    public Task<Result<MeetingLabelDetailDto>> Handle(GetMeetingLabelByIdQuery request, CancellationToken ct) =>
        _service.GetMeetingLabelByIdAsync(request.LabelId, ct);
}
