using EOP.Application.Administration.Users.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Users.Queries;

public sealed record GetSessionsQuery(Guid UserId) : IRequest<Result<IReadOnlyList<UserSessionDto>>>;

public sealed class GetSessionsQueryValidator : AbstractValidator<GetSessionsQuery>
{
    public GetSessionsQueryValidator() => RuleFor(query => query.UserId).NotEmpty();
}

public sealed class GetSessionsQueryHandler : IRequestHandler<GetSessionsQuery, Result<IReadOnlyList<UserSessionDto>>>
{
    private readonly IUserAdministrationService _service;

    public GetSessionsQueryHandler(IUserAdministrationService service) => _service = service;

    public Task<Result<IReadOnlyList<UserSessionDto>>> Handle(
        GetSessionsQuery request,
        CancellationToken cancellationToken) =>
        _service.GetSessionsAsync(request.UserId, cancellationToken);
}
