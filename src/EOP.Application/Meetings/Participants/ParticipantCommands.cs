using EOP.Application.Meetings.Models;
using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.Participants;

public sealed record GetParticipantsQuery(Guid MeetingId) : IRequest<Result<IReadOnlyList<MeetingParticipantDto>>>;

public sealed class GetParticipantsQueryValidator : AbstractValidator<GetParticipantsQuery>
{
    public GetParticipantsQueryValidator() => RuleFor(q => q.MeetingId).NotEmpty();
}

public sealed class GetParticipantsQueryHandler : IRequestHandler<GetParticipantsQuery, Result<IReadOnlyList<MeetingParticipantDto>>>
{
    private readonly IMeetingService _service;
    public GetParticipantsQueryHandler(IMeetingService service) => _service = service;
    public Task<Result<IReadOnlyList<MeetingParticipantDto>>> Handle(GetParticipantsQuery request, CancellationToken ct) =>
        _service.GetParticipantsAsync(request.MeetingId, ct);
}

public sealed record AddUserParticipantCommand(
    Guid MeetingId,
    Guid UserId,
    ParticipantRole Role = ParticipantRole.Participant,
    AttendanceRequirement AttendanceRequirement = AttendanceRequirement.Optional) : IRequest<Result<Guid>>;

public sealed class AddUserParticipantCommandValidator : AbstractValidator<AddUserParticipantCommand>
{
    public AddUserParticipantCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.UserId).NotEmpty();
    }
}

public sealed class AddUserParticipantCommandHandler : IRequestHandler<AddUserParticipantCommand, Result<Guid>>
{
    private readonly IMeetingService _service;
    public AddUserParticipantCommandHandler(IMeetingService service) => _service = service;
    public Task<Result<Guid>> Handle(AddUserParticipantCommand request, CancellationToken ct) =>
        _service.AddUserParticipantAsync(request.MeetingId, new AddUserParticipantRequest(request.UserId, request.Role, request.AttendanceRequirement), ct);
}

public sealed record AddDepartmentParticipantCommand(
    Guid MeetingId,
    Guid DepartmentId,
    ParticipantRole Role = ParticipantRole.Participant,
    AttendanceRequirement AttendanceRequirement = AttendanceRequirement.Optional) : IRequest<Result<Guid>>;

public sealed class AddDepartmentParticipantCommandValidator : AbstractValidator<AddDepartmentParticipantCommand>
{
    public AddDepartmentParticipantCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.DepartmentId).NotEmpty();
    }
}

public sealed class AddDepartmentParticipantCommandHandler : IRequestHandler<AddDepartmentParticipantCommand, Result<Guid>>
{
    private readonly IMeetingService _service;
    public AddDepartmentParticipantCommandHandler(IMeetingService service) => _service = service;
    public Task<Result<Guid>> Handle(AddDepartmentParticipantCommand request, CancellationToken ct) =>
        _service.AddDepartmentParticipantAsync(request.MeetingId, new AddDepartmentParticipantRequest(request.DepartmentId, request.Role, request.AttendanceRequirement), ct);
}

public sealed record AddRoleParticipantCommand(
    Guid MeetingId,
    Guid RoleId,
    ParticipantRole Role = ParticipantRole.Participant,
    AttendanceRequirement AttendanceRequirement = AttendanceRequirement.Optional) : IRequest<Result<Guid>>;

public sealed class AddRoleParticipantCommandValidator : AbstractValidator<AddRoleParticipantCommand>
{
    public AddRoleParticipantCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.RoleId).NotEmpty();
    }
}

public sealed class AddRoleParticipantCommandHandler : IRequestHandler<AddRoleParticipantCommand, Result<Guid>>
{
    private readonly IMeetingService _service;
    public AddRoleParticipantCommandHandler(IMeetingService service) => _service = service;
    public Task<Result<Guid>> Handle(AddRoleParticipantCommand request, CancellationToken ct) =>
        _service.AddRoleParticipantAsync(request.MeetingId, new AddRoleParticipantRequest(request.RoleId, request.Role, request.AttendanceRequirement), ct);
}

public sealed record AddExternalParticipantCommand(
    Guid MeetingId,
    string Email,
    string? Name,
    ParticipantRole Role = ParticipantRole.Guest,
    AttendanceRequirement AttendanceRequirement = AttendanceRequirement.Optional) : IRequest<Result<Guid>>;

public sealed class AddExternalParticipantCommandValidator : AbstractValidator<AddExternalParticipantCommand>
{
    public AddExternalParticipantCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.Email).NotEmpty().EmailAddress();
    }
}

public sealed class AddExternalParticipantCommandHandler : IRequestHandler<AddExternalParticipantCommand, Result<Guid>>
{
    private readonly IMeetingService _service;
    public AddExternalParticipantCommandHandler(IMeetingService service) => _service = service;
    public Task<Result<Guid>> Handle(AddExternalParticipantCommand request, CancellationToken ct) =>
        _service.AddExternalParticipantAsync(request.MeetingId, new AddExternalParticipantRequest(request.Email, request.Name, request.Role, request.AttendanceRequirement), ct);
}

public sealed record RemoveParticipantCommand(Guid MeetingId, Guid ParticipantId) : IRequest<Result>;

public sealed class RemoveParticipantCommandValidator : AbstractValidator<RemoveParticipantCommand>
{
    public RemoveParticipantCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.ParticipantId).NotEmpty();
    }
}

public sealed class RemoveParticipantCommandHandler : IRequestHandler<RemoveParticipantCommand, Result>
{
    private readonly IMeetingService _service;
    public RemoveParticipantCommandHandler(IMeetingService service) => _service = service;
    public Task<Result> Handle(RemoveParticipantCommand request, CancellationToken ct) =>
        _service.RemoveParticipantAsync(request.MeetingId, request.ParticipantId, ct);
}

public sealed record RespondInvitationCommand(Guid MeetingId, Guid ParticipantId, InvitationStatus Status) : IRequest<Result>;

public sealed class RespondInvitationCommandValidator : AbstractValidator<RespondInvitationCommand>
{
    public RespondInvitationCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.ParticipantId).NotEmpty();
    }
}

public sealed class RespondInvitationCommandHandler : IRequestHandler<RespondInvitationCommand, Result>
{
    private readonly IMeetingService _service;
    public RespondInvitationCommandHandler(IMeetingService service) => _service = service;
    public Task<Result> Handle(RespondInvitationCommand request, CancellationToken ct) =>
        _service.RespondInvitationAsync(request.MeetingId, request.ParticipantId, new RespondInvitationRequest(request.Status), ct);
}
