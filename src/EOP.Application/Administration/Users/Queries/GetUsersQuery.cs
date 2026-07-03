using EOP.Application.Administration.Common;
using EOP.Application.Administration.Users.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Users.Queries;

public sealed record GetUsersQuery(int PageNumber, int PageSize, string? Search)
    : IRequest<Result<PaginatedList<UserListItemDto>>>;

public sealed class GetUsersQueryValidator : AbstractValidator<GetUsersQuery>
{
    public GetUsersQueryValidator()
    {
        RuleFor(query => query.PageNumber).GreaterThan(0);
        RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, Result<PaginatedList<UserListItemDto>>>
{
    private readonly IUserAdministrationService _userAdministrationService;

    public GetUsersQueryHandler(IUserAdministrationService userAdministrationService)
    {
        _userAdministrationService = userAdministrationService;
    }

    public Task<Result<PaginatedList<UserListItemDto>>> Handle(
        GetUsersQuery request,
        CancellationToken cancellationToken)
    {
        return _userAdministrationService.GetUsersAsync(
            new PaginationRequest(request.PageNumber, request.PageSize),
            request.Search,
            cancellationToken);
    }
}
