using EOP.Application.Decisions.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Decisions;

public sealed record GetDecisionTypesQuery() : IRequest<Result<IReadOnlyList<DecisionTypeDto>>>;
public sealed class GetDecisionTypesQueryHandler : IRequestHandler<GetDecisionTypesQuery, Result<IReadOnlyList<DecisionTypeDto>>>
{
    private readonly IDecisionService _service;
    public GetDecisionTypesQueryHandler(IDecisionService service) => _service = service;
    public Task<Result<IReadOnlyList<DecisionTypeDto>>> Handle(GetDecisionTypesQuery request, CancellationToken ct) =>
        _service.GetTypesAsync(ct);
}

public sealed record CreateDecisionTypeCommand(string Name, string Code) : IRequest<Result<Guid>>;
public sealed class CreateDecisionTypeCommandValidator : AbstractValidator<CreateDecisionTypeCommand>
{
    public CreateDecisionTypeCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}
public sealed class CreateDecisionTypeCommandHandler : IRequestHandler<CreateDecisionTypeCommand, Result<Guid>>
{
    private readonly IDecisionService _service;
    public CreateDecisionTypeCommandHandler(IDecisionService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateDecisionTypeCommand request, CancellationToken ct) =>
        _service.CreateTypeAsync(request.Name, request.Code, ct);
}

public sealed record UpdateDecisionTypeCommand(Guid TypeId, string Name, string Code, bool IsActive) : IRequest<Result>;
public sealed class UpdateDecisionTypeCommandValidator : AbstractValidator<UpdateDecisionTypeCommand>
{
    public UpdateDecisionTypeCommandValidator()
    {
        RuleFor(x => x.TypeId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}
public sealed class UpdateDecisionTypeCommandHandler : IRequestHandler<UpdateDecisionTypeCommand, Result>
{
    private readonly IDecisionService _service;
    public UpdateDecisionTypeCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(UpdateDecisionTypeCommand request, CancellationToken ct) =>
        _service.UpdateTypeAsync(request.TypeId, request.Name, request.Code, request.IsActive, ct);
}

public sealed record DeleteDecisionTypeCommand(Guid TypeId) : IRequest<Result>;
public sealed class DeleteDecisionTypeCommandValidator : AbstractValidator<DeleteDecisionTypeCommand>
{
    public DeleteDecisionTypeCommandValidator() => RuleFor(x => x.TypeId).NotEmpty();
}
public sealed class DeleteDecisionTypeCommandHandler : IRequestHandler<DeleteDecisionTypeCommand, Result>
{
    private readonly IDecisionService _service;
    public DeleteDecisionTypeCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(DeleteDecisionTypeCommand request, CancellationToken ct) =>
        _service.DeleteTypeAsync(request.TypeId, ct);
}

public sealed record GetDecisionCategoriesQuery() : IRequest<Result<IReadOnlyList<DecisionCategoryDto>>>;
public sealed class GetDecisionCategoriesQueryHandler : IRequestHandler<GetDecisionCategoriesQuery, Result<IReadOnlyList<DecisionCategoryDto>>>
{
    private readonly IDecisionService _service;
    public GetDecisionCategoriesQueryHandler(IDecisionService service) => _service = service;
    public Task<Result<IReadOnlyList<DecisionCategoryDto>>> Handle(GetDecisionCategoriesQuery request, CancellationToken ct) =>
        _service.GetCategoriesAsync(ct);
}

public sealed record CreateDecisionCategoryCommand(string Name, string Code, string? Color) : IRequest<Result<Guid>>;
public sealed class CreateDecisionCategoryCommandValidator : AbstractValidator<CreateDecisionCategoryCommand>
{
    public CreateDecisionCategoryCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Color).MaximumLength(16).When(x => x.Color is not null);
    }
}
public sealed class CreateDecisionCategoryCommandHandler : IRequestHandler<CreateDecisionCategoryCommand, Result<Guid>>
{
    private readonly IDecisionService _service;
    public CreateDecisionCategoryCommandHandler(IDecisionService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateDecisionCategoryCommand request, CancellationToken ct) =>
        _service.CreateCategoryAsync(request.Name, request.Code, request.Color, ct);
}

public sealed record UpdateDecisionCategoryCommand(Guid CategoryId, string Name, string Code, string? Color, bool IsActive) : IRequest<Result>;
public sealed class UpdateDecisionCategoryCommandValidator : AbstractValidator<UpdateDecisionCategoryCommand>
{
    public UpdateDecisionCategoryCommandValidator()
    {
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Color).MaximumLength(16).When(x => x.Color is not null);
    }
}
public sealed class UpdateDecisionCategoryCommandHandler : IRequestHandler<UpdateDecisionCategoryCommand, Result>
{
    private readonly IDecisionService _service;
    public UpdateDecisionCategoryCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(UpdateDecisionCategoryCommand request, CancellationToken ct) =>
        _service.UpdateCategoryAsync(request.CategoryId, request.Name, request.Code, request.Color, request.IsActive, ct);
}

public sealed record DeleteDecisionCategoryCommand(Guid CategoryId) : IRequest<Result>;
public sealed class DeleteDecisionCategoryCommandValidator : AbstractValidator<DeleteDecisionCategoryCommand>
{
    public DeleteDecisionCategoryCommandValidator() => RuleFor(x => x.CategoryId).NotEmpty();
}
public sealed class DeleteDecisionCategoryCommandHandler : IRequestHandler<DeleteDecisionCategoryCommand, Result>
{
    private readonly IDecisionService _service;
    public DeleteDecisionCategoryCommandHandler(IDecisionService service) => _service = service;
    public Task<Result> Handle(DeleteDecisionCategoryCommand request, CancellationToken ct) =>
        _service.DeleteCategoryAsync(request.CategoryId, ct);
}

