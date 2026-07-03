using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Queries;

public sealed record GetPositionByIdQuery(Guid Id) : IRequest<Result<PositionDetailDto>>;

public sealed class GetPositionByIdQueryValidator : AbstractValidator<GetPositionByIdQuery>
{
    public GetPositionByIdQueryValidator() => RuleFor(q => q.Id).NotEmpty();
}

public sealed class GetPositionByIdQueryHandler : IRequestHandler<GetPositionByIdQuery, Result<PositionDetailDto>>
{
    private readonly IOrganizationAdministrationService _service;
    public GetPositionByIdQueryHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<PositionDetailDto>> Handle(GetPositionByIdQuery request, CancellationToken ct) =>
        _service.GetPositionByIdAsync(request.Id, ct);
}
