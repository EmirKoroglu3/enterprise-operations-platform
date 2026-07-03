using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Meetings.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.Catalog.Commands;

public sealed record CreateMeetingTypeCommand(string Name, string Code, string? Description) : IRequest<Result<Guid>>;

public sealed class CreateMeetingTypeCommandValidator : AbstractValidator<CreateMeetingTypeCommand>
{
    public CreateMeetingTypeCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Code).NotEmpty().MaximumLength(50);
    }
}

public sealed class CreateMeetingTypeCommandHandler : IRequestHandler<CreateMeetingTypeCommand, Result<Guid>>
{
    private readonly IMeetingService _service;
    public CreateMeetingTypeCommandHandler(IMeetingService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateMeetingTypeCommand request, CancellationToken ct) =>
        _service.CreateMeetingTypeAsync(new CreateMeetingTypeRequest(request.Name, request.Code, request.Description), ct);
}

public sealed record UpdateMeetingTypeCommand(Guid TypeId, string Name, string? Description, bool IsActive) : IRequest<Result>;

public sealed class UpdateMeetingTypeCommandValidator : AbstractValidator<UpdateMeetingTypeCommand>
{
    public UpdateMeetingTypeCommandValidator()
    {
        RuleFor(c => c.TypeId).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
    }
}

public sealed class UpdateMeetingTypeCommandHandler : IRequestHandler<UpdateMeetingTypeCommand, Result>
{
    private readonly IMeetingService _service;
    public UpdateMeetingTypeCommandHandler(IMeetingService service) => _service = service;
    public Task<Result> Handle(UpdateMeetingTypeCommand request, CancellationToken ct) =>
        _service.UpdateMeetingTypeAsync(request.TypeId, new UpdateMeetingTypeRequest(request.Name, request.Description, request.IsActive), ct);
}

public sealed record DeleteMeetingTypeCommand(Guid TypeId) : IRequest<Result>;

public sealed class DeleteMeetingTypeCommandValidator : AbstractValidator<DeleteMeetingTypeCommand>
{
    public DeleteMeetingTypeCommandValidator() => RuleFor(c => c.TypeId).NotEmpty();
}

public sealed class DeleteMeetingTypeCommandHandler : IRequestHandler<DeleteMeetingTypeCommand, Result>
{
    private readonly IMeetingService _service;
    public DeleteMeetingTypeCommandHandler(IMeetingService service) => _service = service;
    public Task<Result> Handle(DeleteMeetingTypeCommand request, CancellationToken ct) =>
        _service.DeleteMeetingTypeAsync(request.TypeId, ct);
}

public sealed record GetMeetingTypesQuery(int PageNumber, int PageSize) : IRequest<Result<PaginatedList<MeetingTypeListItemDto>>>;

public sealed class GetMeetingTypesQueryValidator : AbstractValidator<GetMeetingTypesQuery>
{
    public GetMeetingTypesQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0);
        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetMeetingTypesQueryHandler : IRequestHandler<GetMeetingTypesQuery, Result<PaginatedList<MeetingTypeListItemDto>>>
{
    private readonly IMeetingService _service;
    public GetMeetingTypesQueryHandler(IMeetingService service) => _service = service;
    public Task<Result<PaginatedList<MeetingTypeListItemDto>>> Handle(GetMeetingTypesQuery request, CancellationToken ct) =>
        _service.GetMeetingTypesAsync(new PaginationRequest(request.PageNumber, request.PageSize), ct);
}

public sealed record GetMeetingTypeByIdQuery(Guid TypeId) : IRequest<Result<MeetingTypeDetailDto>>;

public sealed class GetMeetingTypeByIdQueryValidator : AbstractValidator<GetMeetingTypeByIdQuery>
{
    public GetMeetingTypeByIdQueryValidator() => RuleFor(q => q.TypeId).NotEmpty();
}

public sealed class GetMeetingTypeByIdQueryHandler : IRequestHandler<GetMeetingTypeByIdQuery, Result<MeetingTypeDetailDto>>
{
    private readonly IMeetingService _service;
    public GetMeetingTypeByIdQueryHandler(IMeetingService service) => _service = service;
    public Task<Result<MeetingTypeDetailDto>> Handle(GetMeetingTypeByIdQuery request, CancellationToken ct) =>
        _service.GetMeetingTypeByIdAsync(request.TypeId, ct);
}
