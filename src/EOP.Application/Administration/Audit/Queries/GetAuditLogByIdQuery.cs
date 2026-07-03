using EOP.Application.Administration.Audit.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Audit.Queries;

public sealed record GetAuditLogByIdQuery(Guid AuditLogId) : IRequest<Result<AuditLogDetailDto>>;

public sealed class GetAuditLogByIdQueryValidator : AbstractValidator<GetAuditLogByIdQuery>
{
    public GetAuditLogByIdQueryValidator()
    {
        RuleFor(q => q.AuditLogId).NotEmpty();
    }
}

public sealed class GetAuditLogByIdQueryHandler : IRequestHandler<GetAuditLogByIdQuery, Result<AuditLogDetailDto>>
{
    private readonly IAuditQueryService _service;
    public GetAuditLogByIdQueryHandler(IAuditQueryService service) => _service = service;
    public Task<Result<AuditLogDetailDto>> Handle(GetAuditLogByIdQuery request, CancellationToken ct) =>
        _service.GetAuditLogByIdAsync(request.AuditLogId, ct);
}
