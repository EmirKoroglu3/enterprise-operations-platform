using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Meetings.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Meetings.Catalog;

public sealed record CreateMeetingCategoryCommand(string Name, string Code, string? Color) : IRequest<Result<Guid>>;

public sealed class CreateMeetingCategoryCommandValidator : AbstractValidator<CreateMeetingCategoryCommand>
{
    public CreateMeetingCategoryCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty();
        RuleFor(c => c.Code).NotEmpty();
    }
}

public sealed class CreateMeetingCategoryCommandHandler : IRequestHandler<CreateMeetingCategoryCommand, Result<Guid>>
{
    private readonly IMeetingService _service;
    public CreateMeetingCategoryCommandHandler(IMeetingService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateMeetingCategoryCommand request, CancellationToken ct) =>
        _service.CreateMeetingCategoryAsync(new CreateMeetingCategoryRequest(request.Name, request.Code, request.Color), ct);
}

public sealed record UpdateMeetingCategoryCommand(Guid CategoryId, string Name, string? Color, bool IsActive) : IRequest<Result>;

public sealed class UpdateMeetingCategoryCommandValidator : AbstractValidator<UpdateMeetingCategoryCommand>
{
    public UpdateMeetingCategoryCommandValidator()
    {
        RuleFor(c => c.CategoryId).NotEmpty();
        RuleFor(c => c.Name).NotEmpty();
    }
}

public sealed class UpdateMeetingCategoryCommandHandler : IRequestHandler<UpdateMeetingCategoryCommand, Result>
{
    private readonly IMeetingService _service;
    public UpdateMeetingCategoryCommandHandler(IMeetingService service) => _service = service;
    public Task<Result> Handle(UpdateMeetingCategoryCommand request, CancellationToken ct) =>
        _service.UpdateMeetingCategoryAsync(request.CategoryId, new UpdateMeetingCategoryRequest(request.Name, request.Color, request.IsActive), ct);
}

public sealed record DeleteMeetingCategoryCommand(Guid CategoryId) : IRequest<Result>;

public sealed class DeleteMeetingCategoryCommandValidator : AbstractValidator<DeleteMeetingCategoryCommand>
{
    public DeleteMeetingCategoryCommandValidator() => RuleFor(c => c.CategoryId).NotEmpty();
}

public sealed class DeleteMeetingCategoryCommandHandler : IRequestHandler<DeleteMeetingCategoryCommand, Result>
{
    private readonly IMeetingService _service;
    public DeleteMeetingCategoryCommandHandler(IMeetingService service) => _service = service;
    public Task<Result> Handle(DeleteMeetingCategoryCommand request, CancellationToken ct) =>
        _service.DeleteMeetingCategoryAsync(request.CategoryId, ct);
}

public sealed record GetMeetingCategoriesQuery(int PageNumber, int PageSize) : IRequest<Result<PaginatedList<MeetingCategoryListItemDto>>>;

public sealed class GetMeetingCategoriesQueryValidator : AbstractValidator<GetMeetingCategoriesQuery>
{
    public GetMeetingCategoriesQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0);
        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetMeetingCategoriesQueryHandler : IRequestHandler<GetMeetingCategoriesQuery, Result<PaginatedList<MeetingCategoryListItemDto>>>
{
    private readonly IMeetingService _service;
    public GetMeetingCategoriesQueryHandler(IMeetingService service) => _service = service;
    public Task<Result<PaginatedList<MeetingCategoryListItemDto>>> Handle(GetMeetingCategoriesQuery request, CancellationToken ct) =>
        _service.GetMeetingCategoriesAsync(new PaginationRequest(request.PageNumber, request.PageSize), ct);
}

public sealed record GetMeetingCategoryByIdQuery(Guid CategoryId) : IRequest<Result<MeetingCategoryDetailDto>>;

public sealed class GetMeetingCategoryByIdQueryValidator : AbstractValidator<GetMeetingCategoryByIdQuery>
{
    public GetMeetingCategoryByIdQueryValidator() => RuleFor(q => q.CategoryId).NotEmpty();
}

public sealed class GetMeetingCategoryByIdQueryHandler : IRequestHandler<GetMeetingCategoryByIdQuery, Result<MeetingCategoryDetailDto>>
{
    private readonly IMeetingService _service;
    public GetMeetingCategoryByIdQueryHandler(IMeetingService service) => _service = service;
    public Task<Result<MeetingCategoryDetailDto>> Handle(GetMeetingCategoryByIdQuery request, CancellationToken ct) =>
        _service.GetMeetingCategoryByIdAsync(request.CategoryId, ct);
}
