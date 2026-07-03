using EOP.Application.Tasks.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Tasks;

// Types

public sealed record GetTaskTypesQuery() : IRequest<Result<IReadOnlyList<TaskTypeDto>>>;

public sealed class GetTaskTypesQueryHandler : IRequestHandler<GetTaskTypesQuery, Result<IReadOnlyList<TaskTypeDto>>>
{
    private readonly ITaskService _service;
    public GetTaskTypesQueryHandler(ITaskService service) => _service = service;
    public Task<Result<IReadOnlyList<TaskTypeDto>>> Handle(GetTaskTypesQuery request, CancellationToken ct) =>
        _service.GetTypesAsync(ct);
}

public sealed record CreateTaskTypeCommand(CreateTaskTypeRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateTaskTypeCommandValidator : AbstractValidator<CreateTaskTypeCommand>
{
    public CreateTaskTypeCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).MaximumLength(1000).When(x => x.Request.Description is not null);
    }
}

public sealed class CreateTaskTypeCommandHandler : IRequestHandler<CreateTaskTypeCommand, Result<Guid>>
{
    private readonly ITaskService _service;
    public CreateTaskTypeCommandHandler(ITaskService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateTaskTypeCommand request, CancellationToken ct) =>
        _service.CreateTypeAsync(request.Request, ct);
}

public sealed record UpdateTaskTypeCommand(Guid TypeId, UpdateTaskTypeRequest Request) : IRequest<Result>;

public sealed class UpdateTaskTypeCommandValidator : AbstractValidator<UpdateTaskTypeCommand>
{
    public UpdateTaskTypeCommandValidator()
    {
        RuleFor(x => x.TypeId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).MaximumLength(1000).When(x => x.Request.Description is not null);
    }
}

public sealed class UpdateTaskTypeCommandHandler : IRequestHandler<UpdateTaskTypeCommand, Result>
{
    private readonly ITaskService _service;
    public UpdateTaskTypeCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(UpdateTaskTypeCommand request, CancellationToken ct) =>
        _service.UpdateTypeAsync(request.TypeId, request.Request, ct);
}

public sealed record DeleteTaskTypeCommand(Guid TypeId) : IRequest<Result>;

public sealed class DeleteTaskTypeCommandValidator : AbstractValidator<DeleteTaskTypeCommand>
{
    public DeleteTaskTypeCommandValidator() => RuleFor(x => x.TypeId).NotEmpty();
}

public sealed class DeleteTaskTypeCommandHandler : IRequestHandler<DeleteTaskTypeCommand, Result>
{
    private readonly ITaskService _service;
    public DeleteTaskTypeCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(DeleteTaskTypeCommand request, CancellationToken ct) =>
        _service.DeleteTypeAsync(request.TypeId, ct);
}

// Categories

public sealed record GetTaskCategoriesQuery() : IRequest<Result<IReadOnlyList<TaskCategoryDto>>>;

public sealed class GetTaskCategoriesQueryHandler : IRequestHandler<GetTaskCategoriesQuery, Result<IReadOnlyList<TaskCategoryDto>>>
{
    private readonly ITaskService _service;
    public GetTaskCategoriesQueryHandler(ITaskService service) => _service = service;
    public Task<Result<IReadOnlyList<TaskCategoryDto>>> Handle(GetTaskCategoriesQuery request, CancellationToken ct) =>
        _service.GetCategoriesAsync(ct);
}

public sealed record CreateTaskCategoryCommand(CreateTaskCategoryRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateTaskCategoryCommandValidator : AbstractValidator<CreateTaskCategoryCommand>
{
    public CreateTaskCategoryCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).MaximumLength(1000).When(x => x.Request.Description is not null);
        RuleFor(x => x.Request.Color).MaximumLength(16).When(x => x.Request.Color is not null);
    }
}

public sealed class CreateTaskCategoryCommandHandler : IRequestHandler<CreateTaskCategoryCommand, Result<Guid>>
{
    private readonly ITaskService _service;
    public CreateTaskCategoryCommandHandler(ITaskService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateTaskCategoryCommand request, CancellationToken ct) =>
        _service.CreateCategoryAsync(request.Request, ct);
}

public sealed record UpdateTaskCategoryCommand(Guid CategoryId, UpdateTaskCategoryRequest Request) : IRequest<Result>;

public sealed class UpdateTaskCategoryCommandValidator : AbstractValidator<UpdateTaskCategoryCommand>
{
    public UpdateTaskCategoryCommandValidator()
    {
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).MaximumLength(1000).When(x => x.Request.Description is not null);
        RuleFor(x => x.Request.Color).MaximumLength(16).When(x => x.Request.Color is not null);
    }
}

public sealed class UpdateTaskCategoryCommandHandler : IRequestHandler<UpdateTaskCategoryCommand, Result>
{
    private readonly ITaskService _service;
    public UpdateTaskCategoryCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(UpdateTaskCategoryCommand request, CancellationToken ct) =>
        _service.UpdateCategoryAsync(request.CategoryId, request.Request, ct);
}

public sealed record DeleteTaskCategoryCommand(Guid CategoryId) : IRequest<Result>;

public sealed class DeleteTaskCategoryCommandValidator : AbstractValidator<DeleteTaskCategoryCommand>
{
    public DeleteTaskCategoryCommandValidator() => RuleFor(x => x.CategoryId).NotEmpty();
}

public sealed class DeleteTaskCategoryCommandHandler : IRequestHandler<DeleteTaskCategoryCommand, Result>
{
    private readonly ITaskService _service;
    public DeleteTaskCategoryCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(DeleteTaskCategoryCommand request, CancellationToken ct) =>
        _service.DeleteCategoryAsync(request.CategoryId, ct);
}

// Tags

public sealed record GetTaskTagsQuery() : IRequest<Result<IReadOnlyList<TaskTagDto>>>;

public sealed class GetTaskTagsQueryHandler : IRequestHandler<GetTaskTagsQuery, Result<IReadOnlyList<TaskTagDto>>>
{
    private readonly ITaskService _service;
    public GetTaskTagsQueryHandler(ITaskService service) => _service = service;
    public Task<Result<IReadOnlyList<TaskTagDto>>> Handle(GetTaskTagsQuery request, CancellationToken ct) =>
        _service.GetTagsAsync(ct);
}

public sealed record CreateTaskTagCommand(CreateTaskTagRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateTaskTagCommandValidator : AbstractValidator<CreateTaskTagCommand>
{
    public CreateTaskTagCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.Color).MaximumLength(16).When(x => x.Request.Color is not null);
    }
}

public sealed class CreateTaskTagCommandHandler : IRequestHandler<CreateTaskTagCommand, Result<Guid>>
{
    private readonly ITaskService _service;
    public CreateTaskTagCommandHandler(ITaskService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateTaskTagCommand request, CancellationToken ct) =>
        _service.CreateTagAsync(request.Request, ct);
}

public sealed record UpdateTaskTagCommand(Guid TagId, UpdateTaskTagRequest Request) : IRequest<Result>;

public sealed class UpdateTaskTagCommandValidator : AbstractValidator<UpdateTaskTagCommand>
{
    public UpdateTaskTagCommandValidator()
    {
        RuleFor(x => x.TagId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.Color).MaximumLength(16).When(x => x.Request.Color is not null);
    }
}

public sealed class UpdateTaskTagCommandHandler : IRequestHandler<UpdateTaskTagCommand, Result>
{
    private readonly ITaskService _service;
    public UpdateTaskTagCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(UpdateTaskTagCommand request, CancellationToken ct) =>
        _service.UpdateTagAsync(request.TagId, request.Request, ct);
}

public sealed record DeleteTaskTagCommand(Guid TagId) : IRequest<Result>;

public sealed class DeleteTaskTagCommandValidator : AbstractValidator<DeleteTaskTagCommand>
{
    public DeleteTaskTagCommandValidator() => RuleFor(x => x.TagId).NotEmpty();
}

public sealed class DeleteTaskTagCommandHandler : IRequestHandler<DeleteTaskTagCommand, Result>
{
    private readonly ITaskService _service;
    public DeleteTaskTagCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(DeleteTaskTagCommand request, CancellationToken ct) =>
        _service.DeleteTagAsync(request.TagId, ct);
}

// Templates

public sealed record GetTaskTemplatesQuery() : IRequest<Result<IReadOnlyList<TaskTemplateDto>>>;

public sealed class GetTaskTemplatesQueryHandler : IRequestHandler<GetTaskTemplatesQuery, Result<IReadOnlyList<TaskTemplateDto>>>
{
    private readonly ITaskService _service;
    public GetTaskTemplatesQueryHandler(ITaskService service) => _service = service;
    public Task<Result<IReadOnlyList<TaskTemplateDto>>> Handle(GetTaskTemplatesQuery request, CancellationToken ct) =>
        _service.GetTemplatesAsync(ct);
}

public sealed record CreateTaskTemplateCommand(CreateTaskTemplateRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateTaskTemplateCommandValidator : AbstractValidator<CreateTaskTemplateCommand>
{
    public CreateTaskTemplateCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).MaximumLength(2000).When(x => x.Request.Description is not null);
    }
}

public sealed class CreateTaskTemplateCommandHandler : IRequestHandler<CreateTaskTemplateCommand, Result<Guid>>
{
    private readonly ITaskService _service;
    public CreateTaskTemplateCommandHandler(ITaskService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateTaskTemplateCommand request, CancellationToken ct) =>
        _service.CreateTemplateAsync(request.Request, ct);
}

public sealed record UpdateTaskTemplateCommand(Guid TemplateId, UpdateTaskTemplateRequest Request) : IRequest<Result>;

public sealed class UpdateTaskTemplateCommandValidator : AbstractValidator<UpdateTaskTemplateCommand>
{
    public UpdateTaskTemplateCommandValidator()
    {
        RuleFor(x => x.TemplateId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).MaximumLength(2000).When(x => x.Request.Description is not null);
    }
}

public sealed class UpdateTaskTemplateCommandHandler : IRequestHandler<UpdateTaskTemplateCommand, Result>
{
    private readonly ITaskService _service;
    public UpdateTaskTemplateCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(UpdateTaskTemplateCommand request, CancellationToken ct) =>
        _service.UpdateTemplateAsync(request.TemplateId, request.Request, ct);
}

public sealed record DeleteTaskTemplateCommand(Guid TemplateId) : IRequest<Result>;

public sealed class DeleteTaskTemplateCommandValidator : AbstractValidator<DeleteTaskTemplateCommand>
{
    public DeleteTaskTemplateCommandValidator() => RuleFor(x => x.TemplateId).NotEmpty();
}

public sealed class DeleteTaskTemplateCommandHandler : IRequestHandler<DeleteTaskTemplateCommand, Result>
{
    private readonly ITaskService _service;
    public DeleteTaskTemplateCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(DeleteTaskTemplateCommand request, CancellationToken ct) =>
        _service.DeleteTemplateAsync(request.TemplateId, ct);
}

// SLA policies

public sealed record GetTaskSlaPoliciesQuery() : IRequest<Result<IReadOnlyList<TaskSlaPolicyDto>>>;

public sealed class GetTaskSlaPoliciesQueryHandler : IRequestHandler<GetTaskSlaPoliciesQuery, Result<IReadOnlyList<TaskSlaPolicyDto>>>
{
    private readonly ITaskService _service;
    public GetTaskSlaPoliciesQueryHandler(ITaskService service) => _service = service;
    public Task<Result<IReadOnlyList<TaskSlaPolicyDto>>> Handle(GetTaskSlaPoliciesQuery request, CancellationToken ct) =>
        _service.GetSlaPoliciesAsync(ct);
}

public sealed record CreateTaskSlaPolicyCommand(CreateTaskSlaPolicyRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateTaskSlaPolicyCommandValidator : AbstractValidator<CreateTaskSlaPolicyCommand>
{
    public CreateTaskSlaPolicyCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).MaximumLength(1000).When(x => x.Request.Description is not null);
        RuleFor(x => x.Request.WarningHoursBeforeDue).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Request.EscalationHoursAfterDue).GreaterThanOrEqualTo(0);
    }
}

public sealed class CreateTaskSlaPolicyCommandHandler : IRequestHandler<CreateTaskSlaPolicyCommand, Result<Guid>>
{
    private readonly ITaskService _service;
    public CreateTaskSlaPolicyCommandHandler(ITaskService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateTaskSlaPolicyCommand request, CancellationToken ct) =>
        _service.CreateSlaPolicyAsync(request.Request, ct);
}

public sealed record UpdateTaskSlaPolicyCommand(Guid SlaPolicyId, UpdateTaskSlaPolicyRequest Request) : IRequest<Result>;

public sealed class UpdateTaskSlaPolicyCommandValidator : AbstractValidator<UpdateTaskSlaPolicyCommand>
{
    public UpdateTaskSlaPolicyCommandValidator()
    {
        RuleFor(x => x.SlaPolicyId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).MaximumLength(1000).When(x => x.Request.Description is not null);
        RuleFor(x => x.Request.WarningHoursBeforeDue).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Request.EscalationHoursAfterDue).GreaterThanOrEqualTo(0);
    }
}

public sealed class UpdateTaskSlaPolicyCommandHandler : IRequestHandler<UpdateTaskSlaPolicyCommand, Result>
{
    private readonly ITaskService _service;
    public UpdateTaskSlaPolicyCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(UpdateTaskSlaPolicyCommand request, CancellationToken ct) =>
        _service.UpdateSlaPolicyAsync(request.SlaPolicyId, request.Request, ct);
}

public sealed record DeleteTaskSlaPolicyCommand(Guid SlaPolicyId) : IRequest<Result>;

public sealed class DeleteTaskSlaPolicyCommandValidator : AbstractValidator<DeleteTaskSlaPolicyCommand>
{
    public DeleteTaskSlaPolicyCommandValidator() => RuleFor(x => x.SlaPolicyId).NotEmpty();
}

public sealed class DeleteTaskSlaPolicyCommandHandler : IRequestHandler<DeleteTaskSlaPolicyCommand, Result>
{
    private readonly ITaskService _service;
    public DeleteTaskSlaPolicyCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(DeleteTaskSlaPolicyCommand request, CancellationToken ct) =>
        _service.DeleteSlaPolicyAsync(request.SlaPolicyId, ct);
}

// Kanban columns

public sealed record GetTaskKanbanColumnsQuery() : IRequest<Result<IReadOnlyList<TaskKanbanColumnDto>>>;

public sealed class GetTaskKanbanColumnsQueryHandler : IRequestHandler<GetTaskKanbanColumnsQuery, Result<IReadOnlyList<TaskKanbanColumnDto>>>
{
    private readonly ITaskService _service;
    public GetTaskKanbanColumnsQueryHandler(ITaskService service) => _service = service;
    public Task<Result<IReadOnlyList<TaskKanbanColumnDto>>> Handle(GetTaskKanbanColumnsQuery request, CancellationToken ct) =>
        _service.GetKanbanColumnsAsync(ct);
}

public sealed record CreateTaskKanbanColumnCommand(CreateTaskKanbanColumnRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateTaskKanbanColumnCommandValidator : AbstractValidator<CreateTaskKanbanColumnCommand>
{
    public CreateTaskKanbanColumnCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.OrderIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Request.SwimlaneKey).MaximumLength(64).When(x => x.Request.SwimlaneKey is not null);
    }
}

public sealed class CreateTaskKanbanColumnCommandHandler : IRequestHandler<CreateTaskKanbanColumnCommand, Result<Guid>>
{
    private readonly ITaskService _service;
    public CreateTaskKanbanColumnCommandHandler(ITaskService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateTaskKanbanColumnCommand request, CancellationToken ct) =>
        _service.CreateKanbanColumnAsync(request.Request, ct);
}

public sealed record UpdateTaskKanbanColumnCommand(Guid ColumnId, UpdateTaskKanbanColumnRequest Request) : IRequest<Result>;

public sealed class UpdateTaskKanbanColumnCommandValidator : AbstractValidator<UpdateTaskKanbanColumnCommand>
{
    public UpdateTaskKanbanColumnCommandValidator()
    {
        RuleFor(x => x.ColumnId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.OrderIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Request.SwimlaneKey).MaximumLength(64).When(x => x.Request.SwimlaneKey is not null);
    }
}

public sealed class UpdateTaskKanbanColumnCommandHandler : IRequestHandler<UpdateTaskKanbanColumnCommand, Result>
{
    private readonly ITaskService _service;
    public UpdateTaskKanbanColumnCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(UpdateTaskKanbanColumnCommand request, CancellationToken ct) =>
        _service.UpdateKanbanColumnAsync(request.ColumnId, request.Request, ct);
}

public sealed record DeleteTaskKanbanColumnCommand(Guid ColumnId) : IRequest<Result>;

public sealed class DeleteTaskKanbanColumnCommandValidator : AbstractValidator<DeleteTaskKanbanColumnCommand>
{
    public DeleteTaskKanbanColumnCommandValidator() => RuleFor(x => x.ColumnId).NotEmpty();
}

public sealed class DeleteTaskKanbanColumnCommandHandler : IRequestHandler<DeleteTaskKanbanColumnCommand, Result>
{
    private readonly ITaskService _service;
    public DeleteTaskKanbanColumnCommandHandler(ITaskService service) => _service = service;
    public Task<Result> Handle(DeleteTaskKanbanColumnCommand request, CancellationToken ct) =>
        _service.DeleteKanbanColumnAsync(request.ColumnId, ct);
}
