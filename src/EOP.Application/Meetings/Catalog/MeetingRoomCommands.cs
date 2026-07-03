using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Meetings.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.Catalog;

public sealed record CreateMeetingRoomCommand(string Name, string Code, int Capacity, string? Location = null) : IRequest<Result<Guid>>;

public sealed class CreateMeetingRoomCommandValidator : AbstractValidator<CreateMeetingRoomCommand>
{
    public CreateMeetingRoomCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty();
        RuleFor(c => c.Code).NotEmpty();
        RuleFor(c => c.Capacity).GreaterThan(0);
    }
}

public sealed class CreateMeetingRoomCommandHandler : IRequestHandler<CreateMeetingRoomCommand, Result<Guid>>
{
    private readonly IMeetingService _service;
    public CreateMeetingRoomCommandHandler(IMeetingService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateMeetingRoomCommand request, CancellationToken ct) =>
        _service.CreateMeetingRoomAsync(new CreateMeetingRoomRequest(request.Name, request.Code, request.Capacity, request.Location), ct);
}

public sealed record UpdateMeetingRoomCommand(Guid RoomId, string Name, string? Location, int Capacity, bool IsActive) : IRequest<Result>;

public sealed class UpdateMeetingRoomCommandValidator : AbstractValidator<UpdateMeetingRoomCommand>
{
    public UpdateMeetingRoomCommandValidator()
    {
        RuleFor(c => c.RoomId).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
        RuleFor(c => c.Capacity).GreaterThan(0);
    }
}

public sealed class UpdateMeetingRoomCommandHandler : IRequestHandler<UpdateMeetingRoomCommand, Result>
{
    private readonly IMeetingService _service;
    public UpdateMeetingRoomCommandHandler(IMeetingService service) => _service = service;
    public Task<Result> Handle(UpdateMeetingRoomCommand request, CancellationToken ct) =>
        _service.UpdateMeetingRoomAsync(request.RoomId, new UpdateMeetingRoomRequest(request.Name, request.Location, request.Capacity, request.IsActive), ct);
}

public sealed record DeleteMeetingRoomCommand(Guid RoomId) : IRequest<Result>;

public sealed class DeleteMeetingRoomCommandValidator : AbstractValidator<DeleteMeetingRoomCommand>
{
    public DeleteMeetingRoomCommandValidator() => RuleFor(c => c.RoomId).NotEmpty();
}

public sealed class DeleteMeetingRoomCommandHandler : IRequestHandler<DeleteMeetingRoomCommand, Result>
{
    private readonly IMeetingService _service;
    public DeleteMeetingRoomCommandHandler(IMeetingService service) => _service = service;
    public Task<Result> Handle(DeleteMeetingRoomCommand request, CancellationToken ct) =>
        _service.DeleteMeetingRoomAsync(request.RoomId, ct);
}

public sealed record GetMeetingRoomsQuery(int PageNumber, int PageSize) : IRequest<Result<PaginatedList<MeetingRoomListItemDto>>>;

public sealed class GetMeetingRoomsQueryValidator : AbstractValidator<GetMeetingRoomsQuery>
{
    public GetMeetingRoomsQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0);
        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetMeetingRoomsQueryHandler : IRequestHandler<GetMeetingRoomsQuery, Result<PaginatedList<MeetingRoomListItemDto>>>
{
    private readonly IMeetingService _service;
    public GetMeetingRoomsQueryHandler(IMeetingService service) => _service = service;
    public Task<Result<PaginatedList<MeetingRoomListItemDto>>> Handle(GetMeetingRoomsQuery request, CancellationToken ct) =>
        _service.GetMeetingRoomsAsync(new PaginationRequest(request.PageNumber, request.PageSize), ct);
}

public sealed record GetMeetingRoomByIdQuery(Guid RoomId) : IRequest<Result<MeetingRoomDetailDto>>;

public sealed class GetMeetingRoomByIdQueryValidator : AbstractValidator<GetMeetingRoomByIdQuery>
{
    public GetMeetingRoomByIdQueryValidator() => RuleFor(q => q.RoomId).NotEmpty();
}

public sealed class GetMeetingRoomByIdQueryHandler : IRequestHandler<GetMeetingRoomByIdQuery, Result<MeetingRoomDetailDto>>
{
    private readonly IMeetingService _service;
    public GetMeetingRoomByIdQueryHandler(IMeetingService service) => _service = service;
    public Task<Result<MeetingRoomDetailDto>> Handle(GetMeetingRoomByIdQuery request, CancellationToken ct) =>
        _service.GetMeetingRoomByIdAsync(request.RoomId, ct);
}
