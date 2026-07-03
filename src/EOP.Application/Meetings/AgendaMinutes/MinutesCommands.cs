using EOP.Application.Meetings.AgendaMinutes.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.AgendaMinutes;

public sealed record GetMinutesQuery(Guid MeetingId) : IRequest<Result<MeetingMinutesDto>>;

public sealed class GetMinutesQueryValidator : AbstractValidator<GetMinutesQuery>
{
    public GetMinutesQueryValidator() => RuleFor(q => q.MeetingId).NotEmpty();
}

public sealed class GetMinutesQueryHandler : IRequestHandler<GetMinutesQuery, Result<MeetingMinutesDto>>
{
    private readonly IAgendaMinutesService _service;
    public GetMinutesQueryHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<MeetingMinutesDto>> Handle(GetMinutesQuery request, CancellationToken ct) =>
        _service.GetMinutesAsync(request.MeetingId, ct);
}

public sealed record EnsureMinutesCommand(Guid MeetingId) : IRequest<Result<Guid>>;

public sealed class EnsureMinutesCommandValidator : AbstractValidator<EnsureMinutesCommand>
{
    public EnsureMinutesCommandValidator() => RuleFor(c => c.MeetingId).NotEmpty();
}

public sealed class EnsureMinutesCommandHandler : IRequestHandler<EnsureMinutesCommand, Result<Guid>>
{
    private readonly IAgendaMinutesService _service;
    public EnsureMinutesCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<Guid>> Handle(EnsureMinutesCommand request, CancellationToken ct) =>
        _service.EnsureMinutesAsync(request.MeetingId, ct);
}

public sealed record AddMinutesSectionCommand(
    Guid MeetingId,
    string Title,
    string ContentHtml,
    int OrderIndex,
    Guid? AgendaItemId = null) : IRequest<Result<Guid>>;

public sealed class AddMinutesSectionCommandValidator : AbstractValidator<AddMinutesSectionCommand>
{
    public AddMinutesSectionCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.Title).NotEmpty().MaximumLength(300);
        RuleFor(c => c.ContentHtml).NotEmpty().MaximumLength(100_000);
        RuleFor(c => c.OrderIndex).GreaterThanOrEqualTo(0);
    }
}

public sealed class AddMinutesSectionCommandHandler : IRequestHandler<AddMinutesSectionCommand, Result<Guid>>
{
    private readonly IAgendaMinutesService _service;
    public AddMinutesSectionCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<Guid>> Handle(AddMinutesSectionCommand request, CancellationToken ct) =>
        _service.AddMinutesSectionAsync(
            request.MeetingId,
            new CreateMinutesSectionRequest(
                request.Title,
                request.ContentHtml,
                request.OrderIndex,
                request.AgendaItemId),
            ct);
}

public sealed record UpdateMinutesSectionCommand(
    Guid MeetingId,
    Guid SectionId,
    string Title,
    string ContentHtml,
    Guid? AgendaItemId) : IRequest<Result>;

public sealed class UpdateMinutesSectionCommandValidator : AbstractValidator<UpdateMinutesSectionCommand>
{
    public UpdateMinutesSectionCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.SectionId).NotEmpty();
        RuleFor(c => c.Title).NotEmpty().MaximumLength(300);
        RuleFor(c => c.ContentHtml).NotEmpty().MaximumLength(100_000);
    }
}

public sealed class UpdateMinutesSectionCommandHandler : IRequestHandler<UpdateMinutesSectionCommand, Result>
{
    private readonly IAgendaMinutesService _service;
    public UpdateMinutesSectionCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result> Handle(UpdateMinutesSectionCommand request, CancellationToken ct) =>
        _service.UpdateMinutesSectionAsync(
            request.MeetingId,
            request.SectionId,
            new UpdateMinutesSectionRequest(request.Title, request.ContentHtml, request.AgendaItemId),
            ct);
}

public sealed record DeleteMinutesSectionCommand(Guid MeetingId, Guid SectionId) : IRequest<Result>;

public sealed class DeleteMinutesSectionCommandValidator : AbstractValidator<DeleteMinutesSectionCommand>
{
    public DeleteMinutesSectionCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.SectionId).NotEmpty();
    }
}

public sealed class DeleteMinutesSectionCommandHandler : IRequestHandler<DeleteMinutesSectionCommand, Result>
{
    private readonly IAgendaMinutesService _service;
    public DeleteMinutesSectionCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result> Handle(DeleteMinutesSectionCommand request, CancellationToken ct) =>
        _service.DeleteMinutesSectionAsync(request.MeetingId, request.SectionId, ct);
}

public sealed record AutoSaveMinutesCommand(Guid MeetingId) : IRequest<Result>;

public sealed class AutoSaveMinutesCommandValidator : AbstractValidator<AutoSaveMinutesCommand>
{
    public AutoSaveMinutesCommandValidator() => RuleFor(c => c.MeetingId).NotEmpty();
}

public sealed class AutoSaveMinutesCommandHandler : IRequestHandler<AutoSaveMinutesCommand, Result>
{
    private readonly IAgendaMinutesService _service;
    public AutoSaveMinutesCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result> Handle(AutoSaveMinutesCommand request, CancellationToken ct) =>
        _service.AutoSaveMinutesAsync(request.MeetingId, ct);
}

public sealed record PublishMinutesCommand(Guid MeetingId) : IRequest<Result>;

public sealed class PublishMinutesCommandValidator : AbstractValidator<PublishMinutesCommand>
{
    public PublishMinutesCommandValidator() => RuleFor(c => c.MeetingId).NotEmpty();
}

public sealed class PublishMinutesCommandHandler : IRequestHandler<PublishMinutesCommand, Result>
{
    private readonly IAgendaMinutesService _service;
    public PublishMinutesCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result> Handle(PublishMinutesCommand request, CancellationToken ct) =>
        _service.PublishMinutesAsync(request.MeetingId, ct);
}

public sealed record GetMinutesVersionsQuery(Guid MeetingId) : IRequest<Result<IReadOnlyList<MinutesVersionDto>>>;

public sealed class GetMinutesVersionsQueryValidator : AbstractValidator<GetMinutesVersionsQuery>
{
    public GetMinutesVersionsQueryValidator() => RuleFor(q => q.MeetingId).NotEmpty();
}

public sealed class GetMinutesVersionsQueryHandler : IRequestHandler<GetMinutesVersionsQuery, Result<IReadOnlyList<MinutesVersionDto>>>
{
    private readonly IAgendaMinutesService _service;
    public GetMinutesVersionsQueryHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<IReadOnlyList<MinutesVersionDto>>> Handle(GetMinutesVersionsQuery request, CancellationToken ct) =>
        _service.GetMinutesVersionsAsync(request.MeetingId, ct);
}

public sealed record RestoreMinutesVersionCommand(Guid MeetingId, Guid VersionId) : IRequest<Result>;

public sealed class RestoreMinutesVersionCommandValidator : AbstractValidator<RestoreMinutesVersionCommand>
{
    public RestoreMinutesVersionCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.VersionId).NotEmpty();
    }
}

public sealed class RestoreMinutesVersionCommandHandler : IRequestHandler<RestoreMinutesVersionCommand, Result>
{
    private readonly IAgendaMinutesService _service;
    public RestoreMinutesVersionCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result> Handle(RestoreMinutesVersionCommand request, CancellationToken ct) =>
        _service.RestoreMinutesVersionAsync(request.MeetingId, request.VersionId, ct);
}

public sealed record AddSpeakerNoteCommand(
    Guid MeetingId,
    Guid SectionId,
    Guid SpeakerUserId,
    string Note,
    DateTimeOffset NotedAt) : IRequest<Result<Guid>>;

public sealed class AddSpeakerNoteCommandValidator : AbstractValidator<AddSpeakerNoteCommand>
{
    public AddSpeakerNoteCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.SectionId).NotEmpty();
        RuleFor(c => c.SpeakerUserId).NotEmpty();
        RuleFor(c => c.Note).NotEmpty().MaximumLength(4000);
    }
}

public sealed class AddSpeakerNoteCommandHandler : IRequestHandler<AddSpeakerNoteCommand, Result<Guid>>
{
    private readonly IAgendaMinutesService _service;
    public AddSpeakerNoteCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<Guid>> Handle(AddSpeakerNoteCommand request, CancellationToken ct) =>
        _service.AddSpeakerNoteAsync(
            request.MeetingId,
            request.SectionId,
            new AddSpeakerNoteRequest(request.SpeakerUserId, request.Note, request.NotedAt),
            ct);
}

public sealed record AddMinutesCommentCommand(
    Guid MeetingId,
    Guid SectionId,
    string Content,
    Guid? MentionedUserId = null) : IRequest<Result<Guid>>;

public sealed class AddMinutesCommentCommandValidator : AbstractValidator<AddMinutesCommentCommand>
{
    public AddMinutesCommentCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.SectionId).NotEmpty();
        RuleFor(c => c.Content).NotEmpty().MaximumLength(4000);
    }
}

public sealed class AddMinutesCommentCommandHandler : IRequestHandler<AddMinutesCommentCommand, Result<Guid>>
{
    private readonly IAgendaMinutesService _service;
    public AddMinutesCommentCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<Guid>> Handle(AddMinutesCommentCommand request, CancellationToken ct) =>
        _service.AddMinutesCommentAsync(
            request.MeetingId,
            request.SectionId,
            new AddMinutesCommentRequest(request.Content, request.MentionedUserId),
            ct);
}
