import os

root = r"c:\Users\emir.koroglu\Desktop\eop\src\EOP.Application\Administration"


def write(path, content):
    full = os.path.join(root, path.replace("/", os.sep))
    os.makedirs(os.path.dirname(full), exist_ok=True)
    with open(full, "w", encoding="utf-8", newline="\n") as f:
        f.write(content)


entities = [
    ("BusinessUnit", "BusinessUnits", "request.Search"),
    ("Company", "Companies", "request.Search"),
    ("Branch", "Branches", "request.CompanyId, request.Search"),
    ("Department", "Departments", "request.BranchId, request.Search"),
    ("Team", "Teams", "request.DepartmentId, request.Search"),
    ("Position", "Positions", "request.Search"),
]

list_params = {
    "BusinessUnits": "string? Search",
    "Companies": "string? Search",
    "Branches": "Guid? CompanyId, string? Search",
    "Departments": "Guid? BranchId, string? Search",
    "Teams": "Guid? DepartmentId, string? Search",
    "Positions": "string? Search",
}

create_fields = {
    "BusinessUnit": ("string Name, string Code, Guid? ParentBusinessUnitId", "new CreateBusinessUnitRequest(request.Name, request.Code, request.ParentBusinessUnitId)", "RuleFor(c => c.Name).NotEmpty(); RuleFor(c => c.Code).NotEmpty();"),
    "Company": ("string Name, string Code, Guid? BusinessUnitId", "new CreateCompanyRequest(request.Name, request.Code, request.BusinessUnitId)", "RuleFor(c => c.Name).NotEmpty(); RuleFor(c => c.Code).NotEmpty();"),
    "Branch": ("Guid CompanyId, string Name, string Code, string? Address", "new CreateBranchRequest(request.CompanyId, request.Name, request.Code, request.Address)", "RuleFor(c => c.CompanyId).NotEmpty(); RuleFor(c => c.Name).NotEmpty(); RuleFor(c => c.Code).NotEmpty();"),
    "Department": ("Guid BranchId, string Name, string Code, Guid? ParentDepartmentId", "new CreateDepartmentRequest(request.BranchId, request.Name, request.Code, request.ParentDepartmentId)", "RuleFor(c => c.BranchId).NotEmpty(); RuleFor(c => c.Name).NotEmpty(); RuleFor(c => c.Code).NotEmpty();"),
    "Team": ("Guid DepartmentId, string Name, string Code", "new CreateTeamRequest(request.DepartmentId, request.Name, request.Code)", "RuleFor(c => c.DepartmentId).NotEmpty(); RuleFor(c => c.Name).NotEmpty(); RuleFor(c => c.Code).NotEmpty();"),
    "Position": ("string Title, string Code, Guid? DepartmentId", "new CreatePositionRequest(request.Title, request.Code, request.DepartmentId)", "RuleFor(c => c.Title).NotEmpty(); RuleFor(c => c.Code).NotEmpty();"),
}

for entity, plural, list_args in entities:
    list_dto = f"{entity}ListItemDto"
    detail_dto = f"{entity}DetailDto"
    lp = list_params[plural]

    write(
        f"Organization/Queries/Get{plural}Query.cs",
        f"""using EOP.Application.Administration.Common;
using EOP.Application.Administration.Organization.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Queries;

public sealed record Get{plural}Query(int PageNumber, int PageSize, {lp})
    : IRequest<Result<PaginatedList<{list_dto}>>>;

public sealed class Get{plural}QueryValidator : AbstractValidator<Get{plural}Query>
{{
    public Get{plural}QueryValidator()
    {{
        RuleFor(q => q.PageNumber).GreaterThan(0);
        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }}
}}

public sealed class Get{plural}QueryHandler : IRequestHandler<Get{plural}Query, Result<PaginatedList<{list_dto}>>>
{{
    private readonly IOrganizationAdministrationService _service;
    public Get{plural}QueryHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<PaginatedList<{list_dto}>>> Handle(Get{plural}Query request, CancellationToken ct) =>
        _service.Get{plural}Async(new PaginationRequest(request.PageNumber, request.PageSize), {list_args}, ct);
}}
""",
    )

    write(
        f"Organization/Queries/Get{entity}ByIdQuery.cs",
        f"""using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Queries;

public sealed record Get{entity}ByIdQuery(Guid Id) : IRequest<Result<{detail_dto}>>;

public sealed class Get{entity}ByIdQueryValidator : AbstractValidator<Get{entity}ByIdQuery>
{{
    public Get{entity}ByIdQueryValidator() => RuleFor(q => q.Id).NotEmpty();
}}

public sealed class Get{entity}ByIdQueryHandler : IRequestHandler<Get{entity}ByIdQuery, Result<{detail_dto}>>
{{
    private readonly IOrganizationAdministrationService _service;
    public Get{entity}ByIdQueryHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<{detail_dto}>> Handle(Get{entity}ByIdQuery request, CancellationToken ct) =>
        _service.Get{entity}ByIdAsync(request.Id, ct);
}}
""",
    )

    cf, req_map, val_rules = create_fields[entity]
    write(
        f"Organization/Commands/Create{entity}Command.cs",
        f"""using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record Create{entity}Command({cf}) : IRequest<Result<Guid>>;

public sealed class Create{entity}CommandValidator : AbstractValidator<Create{entity}Command>
{{
    public Create{entity}CommandValidator()
    {{
        {val_rules}
    }}
}}

public sealed class Create{entity}CommandHandler : IRequestHandler<Create{entity}Command, Result<Guid>>
{{
    private readonly IOrganizationAdministrationService _service;
    public Create{entity}CommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<Guid>> Handle(Create{entity}Command request, CancellationToken ct) =>
        _service.Create{entity}Async({req_map}, ct);
}}
""",
    )

    if entity == "Branch":
        update_cmd = "public sealed record UpdateBranchCommand(Guid Id, string Name, string? Address) : IRequest<Result>;"
        update_handler = "_service.UpdateBranchAsync(request.Id, new UpdateBranchRequest(request.Name, request.Address), ct);"
        update_val = "RuleFor(c => c.Name).NotEmpty();"
    elif entity == "Position":
        update_cmd = "public sealed record UpdatePositionCommand(Guid Id, string Title) : IRequest<Result>;"
        update_handler = "_service.UpdatePositionAsync(request.Id, new UpdatePositionRequest(request.Title), ct);"
        update_val = "RuleFor(c => c.Title).NotEmpty();"
    else:
        update_cmd = f"public sealed record Update{entity}Command(Guid Id, string Name) : IRequest<Result>;"
        update_handler = f"_service.Update{entity}Async(request.Id, new Update{entity}Request(request.Name), ct);"
        update_val = "RuleFor(c => c.Name).NotEmpty();"

    write(
        f"Organization/Commands/Update{entity}Command.cs",
        f"""using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

{update_cmd}

public sealed class Update{entity}CommandValidator : AbstractValidator<Update{entity}Command>
{{
    public Update{entity}CommandValidator()
    {{
        RuleFor(c => c.Id).NotEmpty();
        {update_val}
    }}
}}

public sealed class Update{entity}CommandHandler : IRequestHandler<Update{entity}Command, Result>
{{
    private readonly IOrganizationAdministrationService _service;
    public Update{entity}CommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result> Handle(Update{entity}Command request, CancellationToken ct) =>
        {update_handler}
}}
""",
    )

    write(
        f"Organization/Commands/Delete{entity}Command.cs",
        f"""using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record Delete{entity}Command(Guid Id) : IRequest<Result>;

public sealed class Delete{entity}CommandValidator : AbstractValidator<Delete{entity}Command>
{{
    public Delete{entity}CommandValidator() => RuleFor(c => c.Id).NotEmpty();
}}

public sealed class Delete{entity}CommandHandler : IRequestHandler<Delete{entity}Command, Result>
{{
    private readonly IOrganizationAdministrationService _service;
    public Delete{entity}CommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result> Handle(Delete{entity}Command request, CancellationToken ct) =>
        _service.Delete{entity}Async(request.Id, ct);
}}
""",
    )

write(
    "Organization/Queries/GetOrganizationTreeQuery.cs",
    """using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using MediatR;

namespace EOP.Application.Administration.Organization.Queries;

public sealed record GetOrganizationTreeQuery() : IRequest<Result<OrganizationTreeDto>>;

public sealed class GetOrganizationTreeQueryHandler : IRequestHandler<GetOrganizationTreeQuery, Result<OrganizationTreeDto>>
{
    private readonly IOrganizationAdministrationService _service;
    public GetOrganizationTreeQueryHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<OrganizationTreeDto>> Handle(GetOrganizationTreeQuery request, CancellationToken ct) =>
        _service.GetOrganizationTreeAsync(ct);
}
""",
)

write(
    "Organization/Commands/MoveUserOrganizationCommand.cs",
    """using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Commands;

public sealed record MoveUserOrganizationCommand(
    Guid UserId,
    Guid? BusinessUnitId,
    Guid? CompanyId,
    Guid? BranchId,
    Guid? DepartmentId,
    Guid? TeamId,
    Guid? PositionId) : IRequest<Result>;

public sealed class MoveUserOrganizationCommandValidator : AbstractValidator<MoveUserOrganizationCommand>
{
    public MoveUserOrganizationCommandValidator() => RuleFor(c => c.UserId).NotEmpty();
}

public sealed class MoveUserOrganizationCommandHandler : IRequestHandler<MoveUserOrganizationCommand, Result>
{
    private readonly IOrganizationAdministrationService _service;
    public MoveUserOrganizationCommandHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result> Handle(MoveUserOrganizationCommand request, CancellationToken ct) =>
        _service.MoveUserOrganizationAsync(new MoveUserOrganizationRequest(
            request.UserId, request.BusinessUnitId, request.CompanyId, request.BranchId,
            request.DepartmentId, request.TeamId, request.PositionId), ct);
}
""",
)

print("Done")
