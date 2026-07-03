using EOP.Application.Administration.Common;
using EOP.Application.Administration.Users.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Users.Queries;

public sealed record GetLoginHistoryQuery(Guid UserId, int PageNumber, int PageSize)
    : IRequest<Result<PaginatedList<UserLoginHistoryDto>>>;

public sealed class GetLoginHistoryQueryValidator : AbstractValidator<GetLoginHistoryQuery>
{
    public GetLoginHistoryQueryValidator()
    {
        RuleFor(query => query.UserId).NotEmpty();
        RuleFor(query => query.PageNumber).GreaterThan(0);
        RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetLoginHistoryQueryHandler
    : IRequestHandler<GetLoginHistoryQuery, Result<PaginatedList<UserLoginHistoryDto>>>
{
    private readonly IUserAdministrationService _service;

    public GetLoginHistoryQueryHandler(IUserAdministrationService service) => _service = service;

    public Task<Result<PaginatedList<UserLoginHistoryDto>>> Handle(
        GetLoginHistoryQuery request,
        CancellationToken cancellationToken) =>
        _service.GetLoginHistoryAsync(
            request.UserId,
            new PaginationRequest(request.PageNumber, request.PageSize),
            cancellationToken);
}
