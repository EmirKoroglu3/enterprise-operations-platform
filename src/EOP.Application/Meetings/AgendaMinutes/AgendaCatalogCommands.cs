using EOP.Application.Meetings.AgendaMinutes.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.AgendaMinutes;

public sealed record GetAgendaCategoriesQuery() : IRequest<Result<IReadOnlyList<AgendaCategoryDto>>>;

public sealed class GetAgendaCategoriesQueryHandler : IRequestHandler<GetAgendaCategoriesQuery, Result<IReadOnlyList<AgendaCategoryDto>>>
{
    private readonly IAgendaMinutesService _service;
    public GetAgendaCategoriesQueryHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<IReadOnlyList<AgendaCategoryDto>>> Handle(GetAgendaCategoriesQuery request, CancellationToken ct) =>
        _service.GetAgendaCategoriesAsync(ct);
}

public sealed record GetAgendaTagsQuery() : IRequest<Result<IReadOnlyList<AgendaTagDto>>>;

public sealed class GetAgendaTagsQueryHandler : IRequestHandler<GetAgendaTagsQuery, Result<IReadOnlyList<AgendaTagDto>>>
{
    private readonly IAgendaMinutesService _service;
    public GetAgendaTagsQueryHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<IReadOnlyList<AgendaTagDto>>> Handle(GetAgendaTagsQuery request, CancellationToken ct) =>
        _service.GetAgendaTagsAsync(ct);
}

public sealed record GetAgendaTemplatesQuery() : IRequest<Result<IReadOnlyList<AgendaTemplateDto>>>;

public sealed class GetAgendaTemplatesQueryHandler : IRequestHandler<GetAgendaTemplatesQuery, Result<IReadOnlyList<AgendaTemplateDto>>>
{
    private readonly IAgendaMinutesService _service;
    public GetAgendaTemplatesQueryHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<IReadOnlyList<AgendaTemplateDto>>> Handle(GetAgendaTemplatesQuery request, CancellationToken ct) =>
        _service.GetAgendaTemplatesAsync(ct);
}

public sealed record ApplyAgendaTemplateCommand(Guid MeetingId, Guid TemplateId) : IRequest<Result<Guid>>;

public sealed class ApplyAgendaTemplateCommandValidator : AbstractValidator<ApplyAgendaTemplateCommand>
{
    public ApplyAgendaTemplateCommandValidator()
    {
        RuleFor(c => c.MeetingId).NotEmpty();
        RuleFor(c => c.TemplateId).NotEmpty();
    }
}

public sealed class ApplyAgendaTemplateCommandHandler : IRequestHandler<ApplyAgendaTemplateCommand, Result<Guid>>
{
    private readonly IAgendaMinutesService _service;
    public ApplyAgendaTemplateCommandHandler(IAgendaMinutesService service) => _service = service;
    public Task<Result<Guid>> Handle(ApplyAgendaTemplateCommand request, CancellationToken ct) =>
        _service.ApplyAgendaTemplateAsync(request.MeetingId, request.TemplateId, ct);
}
