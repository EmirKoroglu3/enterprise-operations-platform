using EOP.Application.Administration.Files.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Files.Queries;

public sealed record GetFileByIdQuery(Guid FileId) : IRequest<Result<FileDetailDto>>;

public sealed class GetFileByIdQueryValidator : AbstractValidator<GetFileByIdQuery>
{
    public GetFileByIdQueryValidator()
    {
        RuleFor(q => q.FileId).NotEmpty();
    }
}

public sealed class GetFileByIdQueryHandler : IRequestHandler<GetFileByIdQuery, Result<FileDetailDto>>
{
    private readonly IFileAdministrationService _service;
    public GetFileByIdQueryHandler(IFileAdministrationService service) => _service = service;
    public Task<Result<FileDetailDto>> Handle(GetFileByIdQuery request, CancellationToken ct) =>
        _service.GetFileByIdAsync(request.FileId, ct);
}
