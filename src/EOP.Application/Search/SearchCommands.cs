using EOP.Application.Search.Models;
using EOP.BuildingBlocks.Search;
using EOP.Domain.Search.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Search;

public sealed record SaveSearchCommand(SaveSearchRequest Request) : IRequest<Result<Guid>>;

public sealed class SaveSearchCommandValidator : AbstractValidator<SaveSearchCommand>
{
    public SaveSearchCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Query).NotEmpty().MinimumLength(2);
    }
}

public sealed class SaveSearchCommandHandler : IRequestHandler<SaveSearchCommand, Result<Guid>>
{
    private readonly ISearchService _service;
    public SaveSearchCommandHandler(ISearchService service) => _service = service;
    public Task<Result<Guid>> Handle(SaveSearchCommand request, CancellationToken ct) =>
        _service.SaveSearchAsync(request.Request, ct);
}

public sealed record DeleteSavedSearchCommand(Guid SavedSearchId) : IRequest<Result>;

public sealed class DeleteSavedSearchCommandHandler : IRequestHandler<DeleteSavedSearchCommand, Result>
{
    private readonly ISearchService _service;
    public DeleteSavedSearchCommandHandler(ISearchService service) => _service = service;
    public Task<Result> Handle(DeleteSavedSearchCommand request, CancellationToken ct) =>
        _service.DeleteSavedSearchAsync(request.SavedSearchId, ct);
}

public sealed record PinSavedSearchCommand(Guid SavedSearchId, bool IsPinned) : IRequest<Result>;

public sealed class PinSavedSearchCommandHandler : IRequestHandler<PinSavedSearchCommand, Result>
{
    private readonly ISearchService _service;
    public PinSavedSearchCommandHandler(ISearchService service) => _service = service;
    public Task<Result> Handle(PinSavedSearchCommand request, CancellationToken ct) =>
        _service.PinSavedSearchAsync(request.SavedSearchId, request.IsPinned, ct);
}

public sealed record TriggerSearchIndexJobCommand(SearchIndexJobType JobType) : IRequest<Result>;

public sealed class TriggerSearchIndexJobCommandHandler : IRequestHandler<TriggerSearchIndexJobCommand, Result>
{
    private readonly ISearchService _service;
    public TriggerSearchIndexJobCommandHandler(ISearchService service) => _service = service;
    public Task<Result> Handle(TriggerSearchIndexJobCommand request, CancellationToken ct) =>
        _service.TriggerIndexJobAsync(request.JobType, ct);
}
