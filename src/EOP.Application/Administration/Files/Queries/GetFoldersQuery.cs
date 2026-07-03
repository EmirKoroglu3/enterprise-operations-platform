using EOP.Application.Administration.Files.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;

namespace EOP.Application.Administration.Files.Queries;

public sealed record GetFoldersQuery(int PageNumber, int PageSize, Guid? ParentFolderId) : IRequest<Result<PaginatedList<FolderListItemDto>>>;

public sealed class GetFoldersQueryValidator : AbstractValidator<GetFoldersQuery>
{
    public GetFoldersQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetFoldersQueryHandler : IRequestHandler<GetFoldersQuery, Result<PaginatedList<FolderListItemDto>>>
{
    private readonly IFileAdministrationService _service;
    public GetFoldersQueryHandler(IFileAdministrationService service) => _service = service;
    public Task<Result<PaginatedList<FolderListItemDto>>> Handle(GetFoldersQuery request, CancellationToken ct) =>
        _service.GetFoldersAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.ParentFolderId, ct);
}
