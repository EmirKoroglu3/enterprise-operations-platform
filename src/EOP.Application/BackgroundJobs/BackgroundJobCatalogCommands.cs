using EOP.Application.BackgroundJobs.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.BackgroundJobs;

// Retry policy catalog

public sealed record GetBackgroundJobRetryPoliciesQuery() : IRequest<Result<IReadOnlyList<BackgroundJobRetryPolicyDto>>>;

public sealed class GetBackgroundJobRetryPoliciesQueryValidator : AbstractValidator<GetBackgroundJobRetryPoliciesQuery>
{
    public GetBackgroundJobRetryPoliciesQueryValidator() { }
}

public sealed class GetBackgroundJobRetryPoliciesQueryHandler : IRequestHandler<GetBackgroundJobRetryPoliciesQuery, Result<IReadOnlyList<BackgroundJobRetryPolicyDto>>>
{
    private readonly IBackgroundJobService _service;
    public GetBackgroundJobRetryPoliciesQueryHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<IReadOnlyList<BackgroundJobRetryPolicyDto>>> Handle(GetBackgroundJobRetryPoliciesQuery request, CancellationToken ct) =>
        _service.GetRetryPoliciesAsync(ct);
}

public sealed record GetBackgroundJobRetryPolicyByIdQuery(Guid RetryPolicyId) : IRequest<Result<BackgroundJobRetryPolicyDto>>;

public sealed class GetBackgroundJobRetryPolicyByIdQueryValidator : AbstractValidator<GetBackgroundJobRetryPolicyByIdQuery>
{
    public GetBackgroundJobRetryPolicyByIdQueryValidator() => RuleFor(x => x.RetryPolicyId).NotEmpty();
}

public sealed class GetBackgroundJobRetryPolicyByIdQueryHandler : IRequestHandler<GetBackgroundJobRetryPolicyByIdQuery, Result<BackgroundJobRetryPolicyDto>>
{
    private readonly IBackgroundJobService _service;
    public GetBackgroundJobRetryPolicyByIdQueryHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<BackgroundJobRetryPolicyDto>> Handle(GetBackgroundJobRetryPolicyByIdQuery request, CancellationToken ct) =>
        _service.GetRetryPolicyByIdAsync(request.RetryPolicyId, ct);
}

public sealed record CreateBackgroundJobRetryPolicyCommand(CreateBackgroundJobRetryPolicyRequest Request) : IRequest<Result<Guid>>;

public sealed class CreateBackgroundJobRetryPolicyCommandValidator : AbstractValidator<CreateBackgroundJobRetryPolicyCommand>
{
    public CreateBackgroundJobRetryPolicyCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).MaximumLength(1000).When(x => x.Request.Description is not null);
        RuleFor(x => x.Request.MaxAttempts).InclusiveBetween(1, 20);
        RuleFor(x => x.Request.InitialDelaySeconds).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Request.MaxDelaySeconds).GreaterThanOrEqualTo(x => x.Request.InitialDelaySeconds);
        RuleFor(x => x.Request.BackoffMultiplier).GreaterThan(0);
    }
}

public sealed class CreateBackgroundJobRetryPolicyCommandHandler : IRequestHandler<CreateBackgroundJobRetryPolicyCommand, Result<Guid>>
{
    private readonly IBackgroundJobService _service;
    public CreateBackgroundJobRetryPolicyCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result<Guid>> Handle(CreateBackgroundJobRetryPolicyCommand request, CancellationToken ct) =>
        _service.CreateRetryPolicyAsync(request.Request, ct);
}

public sealed record UpdateBackgroundJobRetryPolicyCommand(Guid RetryPolicyId, UpdateBackgroundJobRetryPolicyRequest Request) : IRequest<Result>;

public sealed class UpdateBackgroundJobRetryPolicyCommandValidator : AbstractValidator<UpdateBackgroundJobRetryPolicyCommand>
{
    public UpdateBackgroundJobRetryPolicyCommandValidator()
    {
        RuleFor(x => x.RetryPolicyId).NotEmpty();
        RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).MaximumLength(1000).When(x => x.Request.Description is not null);
        RuleFor(x => x.Request.MaxAttempts).InclusiveBetween(1, 20);
        RuleFor(x => x.Request.InitialDelaySeconds).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Request.MaxDelaySeconds).GreaterThanOrEqualTo(x => x.Request.InitialDelaySeconds);
        RuleFor(x => x.Request.BackoffMultiplier).GreaterThan(0);
    }
}

public sealed class UpdateBackgroundJobRetryPolicyCommandHandler : IRequestHandler<UpdateBackgroundJobRetryPolicyCommand, Result>
{
    private readonly IBackgroundJobService _service;
    public UpdateBackgroundJobRetryPolicyCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result> Handle(UpdateBackgroundJobRetryPolicyCommand request, CancellationToken ct) =>
        _service.UpdateRetryPolicyAsync(request.RetryPolicyId, request.Request, ct);
}

public sealed record DeleteBackgroundJobRetryPolicyCommand(Guid RetryPolicyId) : IRequest<Result>;

public sealed class DeleteBackgroundJobRetryPolicyCommandValidator : AbstractValidator<DeleteBackgroundJobRetryPolicyCommand>
{
    public DeleteBackgroundJobRetryPolicyCommandValidator() => RuleFor(x => x.RetryPolicyId).NotEmpty();
}

public sealed class DeleteBackgroundJobRetryPolicyCommandHandler : IRequestHandler<DeleteBackgroundJobRetryPolicyCommand, Result>
{
    private readonly IBackgroundJobService _service;
    public DeleteBackgroundJobRetryPolicyCommandHandler(IBackgroundJobService service) => _service = service;
    public Task<Result> Handle(DeleteBackgroundJobRetryPolicyCommand request, CancellationToken ct) =>
        _service.DeleteRetryPolicyAsync(request.RetryPolicyId, ct);
}
