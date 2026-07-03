using EOP.Application.Workflows.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Workflows;

// Categories

public sealed record GetWorkflowCategoriesQuery() : IRequest<Result<IReadOnlyList<WorkflowCategoryDto>>>;

public sealed class GetWorkflowCategoriesQueryValidator : AbstractValidator<GetWorkflowCategoriesQuery>
{
    public GetWorkflowCategoriesQueryValidator() { }
}

public sealed class GetWorkflowCategoriesQueryHandler : IRequestHandler<GetWorkflowCategoriesQuery, Result<IReadOnlyList<WorkflowCategoryDto>>>
{
    private readonly IWorkflowService _service;
    public GetWorkflowCategoriesQueryHandler(IWorkflowService service) => _service = service;
    public Task<Result<IReadOnlyList<WorkflowCategoryDto>>> Handle(GetWorkflowCategoriesQuery request, CancellationToken ct) =>
        _service.GetCategoriesAsync(ct);
}

public sealed record CreateWorkflowCategoryCommand(string Name, string Code, string? Color) : IRequest<Result<Guid>>;

public sealed class CreateWorkflowCategoryCommandValidator : AbstractValidator<CreateWorkflowCategoryCommand>
{
    public CreateWorkflowCategoryCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Color).MaximumLength(16).When(x => x.Color is not null);
    }
}

public sealed class CreateWorkflowCategoryCommandHandler : IRequestHandler<CreateWorkflowCategoryCommand, Result<Guid>>
{
    private readonly IWorkflowService _service;
    public CreateWorkflowCategoryCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateWorkflowCategoryCommand request, CancellationToken ct) =>
        _service.CreateCategoryAsync(request.Name, request.Code, request.Color, ct);
}

public sealed record UpdateWorkflowCategoryCommand(Guid CategoryId, string Name, string Code, string? Color, bool IsActive) : IRequest<Result>;

public sealed class UpdateWorkflowCategoryCommandValidator : AbstractValidator<UpdateWorkflowCategoryCommand>
{
    public UpdateWorkflowCategoryCommandValidator()
    {
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Color).MaximumLength(16).When(x => x.Color is not null);
    }
}

public sealed class UpdateWorkflowCategoryCommandHandler : IRequestHandler<UpdateWorkflowCategoryCommand, Result>
{
    private readonly IWorkflowService _service;
    public UpdateWorkflowCategoryCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(UpdateWorkflowCategoryCommand request, CancellationToken ct) =>
        _service.UpdateCategoryAsync(request.CategoryId, request.Name, request.Code, request.Color, request.IsActive, ct);
}

public sealed record DeleteWorkflowCategoryCommand(Guid CategoryId) : IRequest<Result>;

public sealed class DeleteWorkflowCategoryCommandValidator : AbstractValidator<DeleteWorkflowCategoryCommand>
{
    public DeleteWorkflowCategoryCommandValidator() => RuleFor(x => x.CategoryId).NotEmpty();
}

public sealed class DeleteWorkflowCategoryCommandHandler : IRequestHandler<DeleteWorkflowCategoryCommand, Result>
{
    private readonly IWorkflowService _service;
    public DeleteWorkflowCategoryCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(DeleteWorkflowCategoryCommand request, CancellationToken ct) =>
        _service.DeleteCategoryAsync(request.CategoryId, ct);
}

// Templates

public sealed record GetWorkflowTemplatesQuery() : IRequest<Result<IReadOnlyList<WorkflowTemplateDto>>>;

public sealed class GetWorkflowTemplatesQueryValidator : AbstractValidator<GetWorkflowTemplatesQuery>
{
    public GetWorkflowTemplatesQueryValidator() { }
}

public sealed class GetWorkflowTemplatesQueryHandler : IRequestHandler<GetWorkflowTemplatesQuery, Result<IReadOnlyList<WorkflowTemplateDto>>>
{
    private readonly IWorkflowService _service;
    public GetWorkflowTemplatesQueryHandler(IWorkflowService service) => _service = service;
    public Task<Result<IReadOnlyList<WorkflowTemplateDto>>> Handle(GetWorkflowTemplatesQuery request, CancellationToken ct) =>
        _service.GetTemplatesAsync(ct);
}

public sealed record CreateWorkflowTemplateCommand(CreateWorkflowTemplateRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateWorkflowTemplateCommandValidator : AbstractValidator<CreateWorkflowTemplateCommand>
{
    public CreateWorkflowTemplateCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).MaximumLength(2000).When(x => x.Request.Description is not null);
        RuleFor(x => x.Request.DefinitionJson).MaximumLength(50000).When(x => x.Request.DefinitionJson is not null);
    }
}

public sealed class CreateWorkflowTemplateCommandHandler : IRequestHandler<CreateWorkflowTemplateCommand, Result<Guid>>
{
    private readonly IWorkflowService _service;
    public CreateWorkflowTemplateCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateWorkflowTemplateCommand request, CancellationToken ct) =>
        _service.CreateTemplateAsync(request.Request, ct);
}

public sealed record UpdateWorkflowTemplateCommand(Guid TemplateId, UpdateWorkflowTemplateRequest Request) : IRequest<Result>;

public sealed class UpdateWorkflowTemplateCommandValidator : AbstractValidator<UpdateWorkflowTemplateCommand>
{
    public UpdateWorkflowTemplateCommandValidator()
    {
        RuleFor(x => x.TemplateId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).MaximumLength(2000).When(x => x.Request.Description is not null);
        RuleFor(x => x.Request.DefinitionJson).MaximumLength(50000).When(x => x.Request.DefinitionJson is not null);
    }
}

public sealed class UpdateWorkflowTemplateCommandHandler : IRequestHandler<UpdateWorkflowTemplateCommand, Result>
{
    private readonly IWorkflowService _service;
    public UpdateWorkflowTemplateCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(UpdateWorkflowTemplateCommand request, CancellationToken ct) =>
        _service.UpdateTemplateAsync(request.TemplateId, request.Request, ct);
}

public sealed record DeleteWorkflowTemplateCommand(Guid TemplateId) : IRequest<Result>;

public sealed class DeleteWorkflowTemplateCommandValidator : AbstractValidator<DeleteWorkflowTemplateCommand>
{
    public DeleteWorkflowTemplateCommandValidator() => RuleFor(x => x.TemplateId).NotEmpty();
}

public sealed class DeleteWorkflowTemplateCommandHandler : IRequestHandler<DeleteWorkflowTemplateCommand, Result>
{
    private readonly IWorkflowService _service;
    public DeleteWorkflowTemplateCommandHandler(IWorkflowService service) => _service = service;
    public Task<Result> Handle(DeleteWorkflowTemplateCommand request, CancellationToken ct) =>
        _service.DeleteTemplateAsync(request.TemplateId, ct);
}

