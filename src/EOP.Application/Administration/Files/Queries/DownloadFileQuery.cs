using EOP.Application.Administration.Files.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Files.Queries;

public sealed record DownloadFileQuery(Guid FileId, int? Version) : IRequest<Result<FileDownloadDto>>;

public sealed class DownloadFileQueryValidator : AbstractValidator<DownloadFileQuery>
{
    public DownloadFileQueryValidator()
    {
        RuleFor(q => q.FileId).NotEmpty();
    }
}

public sealed class DownloadFileQueryHandler : IRequestHandler<DownloadFileQuery, Result<FileDownloadDto>>
{
    private readonly IFileAdministrationService _service;
    public DownloadFileQueryHandler(IFileAdministrationService service) => _service = service;
    public Task<Result<FileDownloadDto>> Handle(DownloadFileQuery request, CancellationToken ct) =>
        _service.DownloadFileAsync(request.FileId, request.Version, ct);
}
