using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Meetings.Models;
using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.Catalog;

public sealed record CreateMeetingTemplateCommand(
    string Name,
    string? Description = null,
    Guid? MeetingTypeId = null,
    Guid? CategoryId = null,
    MeetingFormat DefaultFormat = MeetingFormat.Online,
    MeetingScope DefaultScope = MeetingScope.Internal,
    MeetingPriority DefaultPriority = MeetingPriority.Medium,
    int DefaultDurationMinutes = 60) : IRequest<Result<Guid>>;

public sealed class CreateMeetingTemplateCommandValidator : AbstractValidator<CreateMeetingTemplateCommand>
{
    public CreateMeetingTemplateCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty();
        RuleFor(c => c.DefaultDurationMinutes).GreaterThan(0);
    }
}

public sealed class CreateMeetingTemplateCommandHandler : IRequestHandler<CreateMeetingTemplateCommand, Result<Guid>>
{
    private readonly IMeetingService _service;
    public CreateMeetingTemplateCommandHandler(IMeetingService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateMeetingTemplateCommand request, CancellationToken ct) =>
        _service.CreateMeetingTemplateAsync(
            new CreateMeetingTemplateRequest(
                request.Name,
                request.Description,
                request.MeetingTypeId,
                request.CategoryId,
                request.DefaultFormat,
                request.DefaultScope,
                request.DefaultPriority,
                request.DefaultDurationMinutes),
            ct);
}

public sealed record UpdateMeetingTemplateCommand(
    Guid TemplateId,
    string Name,
    string? Description,
    Guid? MeetingTypeId,
    Guid? CategoryId,
    MeetingFormat DefaultFormat,
    MeetingScope DefaultScope,
    MeetingPriority DefaultPriority,
    int DefaultDurationMinutes,
    bool IsActive) : IRequest<Result>;

public sealed class UpdateMeetingTemplateCommandValidator : AbstractValidator<UpdateMeetingTemplateCommand>
{
    public UpdateMeetingTemplateCommandValidator()
    {
        RuleFor(c => c.TemplateId).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
        RuleFor(c => c.DefaultDurationMinutes).GreaterThan(0);
    }
}

public sealed class UpdateMeetingTemplateCommandHandler : IRequestHandler<UpdateMeetingTemplateCommand, Result>
{
    private readonly IMeetingService _service;
    public UpdateMeetingTemplateCommandHandler(IMeetingService service) => _service = service;
    public Task<Result> Handle(UpdateMeetingTemplateCommand request, CancellationToken ct) =>
        _service.UpdateMeetingTemplateAsync(
            request.TemplateId,
            new UpdateMeetingTemplateRequest(
                request.Name,
                request.Description,
                request.MeetingTypeId,
                request.CategoryId,
                request.DefaultFormat,
                request.DefaultScope,
                request.DefaultPriority,
                request.DefaultDurationMinutes,
                request.IsActive),
            ct);
}

public sealed record DeleteMeetingTemplateCommand(Guid TemplateId) : IRequest<Result>;

public sealed class DeleteMeetingTemplateCommandValidator : AbstractValidator<DeleteMeetingTemplateCommand>
{
    public DeleteMeetingTemplateCommandValidator() => RuleFor(c => c.TemplateId).NotEmpty();
}

public sealed class DeleteMeetingTemplateCommandHandler : IRequestHandler<DeleteMeetingTemplateCommand, Result>
{
    private readonly IMeetingService _service;
    public DeleteMeetingTemplateCommandHandler(IMeetingService service) => _service = service;
    public Task<Result> Handle(DeleteMeetingTemplateCommand request, CancellationToken ct) =>
        _service.DeleteMeetingTemplateAsync(request.TemplateId, ct);
}

public sealed record GetMeetingTemplatesQuery(int PageNumber, int PageSize) : IRequest<Result<PaginatedList<MeetingTemplateListItemDto>>>;

public sealed class GetMeetingTemplatesQueryValidator : AbstractValidator<GetMeetingTemplatesQuery>
{
    public GetMeetingTemplatesQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0);
        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetMeetingTemplatesQueryHandler : IRequestHandler<GetMeetingTemplatesQuery, Result<PaginatedList<MeetingTemplateListItemDto>>>
{
    private readonly IMeetingService _service;
    public GetMeetingTemplatesQueryHandler(IMeetingService service) => _service = service;
    public Task<Result<PaginatedList<MeetingTemplateListItemDto>>> Handle(GetMeetingTemplatesQuery request, CancellationToken ct) =>
        _service.GetMeetingTemplatesAsync(new PaginationRequest(request.PageNumber, request.PageSize), ct);
}

public sealed record GetMeetingTemplateByIdQuery(Guid TemplateId) : IRequest<Result<MeetingTemplateDetailDto>>;

public sealed class GetMeetingTemplateByIdQueryValidator : AbstractValidator<GetMeetingTemplateByIdQuery>
{
    public GetMeetingTemplateByIdQueryValidator() => RuleFor(q => q.TemplateId).NotEmpty();
}

public sealed class GetMeetingTemplateByIdQueryHandler : IRequestHandler<GetMeetingTemplateByIdQuery, Result<MeetingTemplateDetailDto>>
{
    private readonly IMeetingService _service;
    public GetMeetingTemplateByIdQueryHandler(IMeetingService service) => _service = service;
    public Task<Result<MeetingTemplateDetailDto>> Handle(GetMeetingTemplateByIdQuery request, CancellationToken ct) =>
        _service.GetMeetingTemplateByIdAsync(request.TemplateId, ct);
}
