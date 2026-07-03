using EOP.Application.Administration.Settings.Models;
using EOP.Domain.Administration.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Settings.Queries;

public sealed record GetSettingByKeyQuery(SettingCategory Category, string Key) : IRequest<Result<SettingDetailDto>>;

public sealed class GetSettingByKeyQueryValidator : AbstractValidator<GetSettingByKeyQuery>
{
    public GetSettingByKeyQueryValidator()
    {
        RuleFor(q => q.Key).NotEmpty();
    }
}

public sealed class GetSettingByKeyQueryHandler : IRequestHandler<GetSettingByKeyQuery, Result<SettingDetailDto>>
{
    private readonly ISettingsAdministrationService _service;
    public GetSettingByKeyQueryHandler(ISettingsAdministrationService service) => _service = service;
    public Task<Result<SettingDetailDto>> Handle(GetSettingByKeyQuery request, CancellationToken ct) =>
        _service.GetSettingByKeyAsync(request.Category, request.Key, ct);
}
