using EOP.Application.Meetings.Models;
using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.Documents;

public sealed record GetDocumentsQuery(Guid MeetingId) : IRequest<Result<IReadOnlyList<MeetingDocumentDto>>>;

public sealed class GetDocumentsQueryValidator : AbstractValidator<GetDocumentsQuery>
{
    public GetDocumentsQueryValidator() => RuleFor(q => q.MeetingId).NotEmpty();
}

public sealed class GetDocumentsQueryHandler : IRequestHandler<GetDocumentsQuery, Result<IReadOnlyList<MeetingDocumentDto>>>
{
    private readonly IMeetingService _service;
    public GetDocumentsQueryHandler(IMeetingService service) => _service = service;
    public Task<Result<IReadOnlyList<MeetingDocumentDto>>> Handle(GetDocumentsQuery request, CancellationToken ct) =>
        _service.GetDocumentsAsync(request.MeetingId, ct);
}

public sealed record AddDocumentCommand(
    Guid MeetingId,
    MeetingDocumentType DocumentType,
    string FileName,
    string ContentType,
    long SizeInBytes,
    string StorageKey,
    Guid? StoredFileId = null) : IRequest<Result<Guid>>;

public sealed class AddDocumentCommandValidator : AbstractValidator<AddDocumentCommand>
{
    public AddDocumentCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.FileName).NotEmpty().MaximumLength(500);
        RuleFor(c => c.ContentType).NotEmpty().MaximumLength(200);
        RuleFor(c => c.StorageKey).NotEmpty().MaximumLength(1000);
        RuleFor(c => c.SizeInBytes).GreaterThan(0).LessThanOrEqualTo(52_428_800);
    }
}

public sealed class AddDocumentCommandHandler : IRequestHandler<AddDocumentCommand, Result<Guid>>
{
    private readonly IMeetingService _service;
    public AddDocumentCommandHandler(IMeetingService service) => _service = service;
    public Task<Result<Guid>> Handle(AddDocumentCommand request, CancellationToken ct) =>
        _service.AddDocumentAsync(
            request.MeetingId,
            new AddMeetingDocumentRequest(
                request.DocumentType,
                request.FileName,
                request.ContentType,
                request.SizeInBytes,
                request.StorageKey,
                request.StoredFileId),
            ct);
}

public sealed record RemoveDocumentCommand(Guid MeetingId, Guid DocumentId) : IRequest<Result>;

public sealed class RemoveDocumentCommandValidator : AbstractValidator<RemoveDocumentCommand>
{
    public RemoveDocumentCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.DocumentId).NotEmpty();
    }
}

public sealed class RemoveDocumentCommandHandler : IRequestHandler<RemoveDocumentCommand, Result>
{
    private readonly IMeetingService _service;
    public RemoveDocumentCommandHandler(IMeetingService service) => _service = service;
    public Task<Result> Handle(RemoveDocumentCommand request, CancellationToken ct) =>
        _service.RemoveDocumentAsync(request.MeetingId, request.DocumentId, ct);
}
