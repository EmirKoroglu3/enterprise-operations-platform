using EOP.Application.Administration.Files.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;

namespace EOP.Application.Administration.Files.Queries;

public sealed record GetFilesQuery(int PageNumber, int PageSize, Guid? FolderId, string? Search) : IRequest<Result<PaginatedList<FileListItemDto>>>;

public sealed class GetFilesQueryValidator : AbstractValidator<GetFilesQuery>
{
    public GetFilesQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetFilesQueryHandler : IRequestHandler<GetFilesQuery, Result<PaginatedList<FileListItemDto>>>
{
    private readonly IFileAdministrationService _service;
    public GetFilesQueryHandler(IFileAdministrationService service) => _service = service;
    public Task<Result<PaginatedList<FileListItemDto>>> Handle(GetFilesQuery request, CancellationToken ct) =>
        _service.GetFilesAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.FolderId, request.Search, ct);
}
