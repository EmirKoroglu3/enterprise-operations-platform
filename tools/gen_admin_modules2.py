import os

root = r"c:\Users\emir.koroglu\Desktop\eop\src\EOP.Application\Administration"


def write(path, content):
    full = os.path.join(root, path.replace("/", os.sep))
    os.makedirs(os.path.dirname(full), exist_ok=True)
    with open(full, "w", encoding="utf-8", newline="\n") as f:
        f.write(content)


def gen_module(module, iface_content, dtos_content, items):
    write(f"{module}/I{module.rstrip('s')}AdministrationService.cs" if module != "NotificationTemplates" else f"{module}/INotificationTemplateService.cs", iface_content)
    write(f"{module}/Models/{module.rstrip('s')}Dtos.cs" if module not in ("Audit", "NotificationTemplates") else f"{module}/Models/{'Audit' if module=='Audit' else 'NotificationTemplate'}Dtos.cs", dtos_content)
    for name, ret, params, call, rules, folder in items:
        iret = "Result" if ret is None else f"Result<{ret}>"
        extra = ""
        if ret and "PaginatedList" in ret:
            extra = "using EOP.Application.Administration.Common;\nusing EOP.Application.Common.Models;\n"
        svc_iface = {
            "Audit": "IAuditQueryService",
            "Settings": "ISettingsAdministrationService",
            "Files": "IFileAdministrationService",
            "NotificationTemplates": "INotificationTemplateService",
            "Dashboards": "IDashboardAdministrationService",
        }[module]
        models_ns = f"EOP.Application.Administration.{module}.Models"
        dto_file = "AuditDtos" if module == "Audit" else ("NotificationTemplateDtos" if module == "NotificationTemplates" else f"{module.rstrip('s')}Dtos")
        if module == "Settings":
            models_ns = "EOP.Application.Administration.Settings.Models"
        write(f"{module}/{folder}/{name}.cs", f"""using {models_ns};
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
{extra}
namespace EOP.Application.Administration.{module}.{folder};

public sealed record {name}({params}) : IRequest<{iret}>;

public sealed class {name}Validator : AbstractValidator<{name}>
{{
    public {name}Validator()
    {{
        {rules}
    }}
}}

public sealed class {name}Handler : IRequestHandler<{name}, {iret}>
{{
    private readonly {svc_iface} _service;
    public {name}Handler({svc_iface} service) => _service = service;
    public Task<{iret}> Handle({name} request, CancellationToken ct) =>
        _service.{call};
}}
""")


# Audit
write("Audit/IAuditQueryService.cs", """using EOP.Application.Administration.Audit.Models;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Domain.Identity.Enums;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.Audit;

public interface IAuditQueryService
{
    Task<Result<PaginatedList<AuditLogListItemDto>>> GetAuditLogsAsync(AuditLogFilter filter, PaginationRequest pagination, CancellationToken cancellationToken = default);
    Task<Result<AuditLogDetailDto>> GetAuditLogByIdAsync(Guid auditLogId, CancellationToken cancellationToken = default);
    Task<Result<PaginatedList<AuditLogListItemDto>>> GetUserActivityAsync(Guid userId, PaginationRequest pagination, CancellationToken cancellationToken = default);
    Task<Result<byte[]>> ExportAuditLogsAsync(AuditLogFilter filter, CancellationToken cancellationToken = default);
}
""")

write("Audit/Models/AuditDtos.cs", """using EOP.Domain.Identity.Enums;

namespace EOP.Application.Administration.Audit.Models;

public sealed record AuditLogListItemDto(
    Guid Id, Guid? UserId, AuditAction Action, string EntityType, Guid? EntityId, DateTimeOffset Timestamp);

public sealed record AuditLogDetailDto(
    Guid Id, Guid? TenantId, Guid? UserId, AuditAction Action, string EntityType, Guid? EntityId,
    string? OldValues, string? NewValues, string? IpAddress, string? UserAgent, Guid? CorrelationId, DateTimeOffset Timestamp);

public sealed record AuditLogFilter(
    Guid? UserId = null,
    AuditAction? Action = null,
    string? EntityType = null,
    DateTimeOffset? From = null,
    DateTimeOffset? To = null,
    string? Search = null);
""")

audit_items = [
    ("GetAuditLogsQuery", "PaginatedList<AuditLogListItemDto>", "int PageNumber, int PageSize, Guid? UserId, AuditAction? Action, string? EntityType, DateTimeOffset? From, DateTimeOffset? To, string? Search",
     "GetAuditLogsAsync(new AuditLogFilter(request.UserId, request.Action, request.EntityType, request.From, request.To, request.Search), new PaginationRequest(request.PageNumber, request.PageSize), ct)",
     "RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);", "Queries"),
    ("GetAuditLogByIdQuery", "AuditLogDetailDto", "Guid AuditLogId", "GetAuditLogByIdAsync(request.AuditLogId, ct)", "RuleFor(q => q.AuditLogId).NotEmpty();", "Queries"),
    ("GetUserActivityQuery", "PaginatedList<AuditLogListItemDto>", "Guid UserId, int PageNumber, int PageSize",
     "GetUserActivityAsync(request.UserId, new PaginationRequest(request.PageNumber, request.PageSize), ct)",
     "RuleFor(q => q.UserId).NotEmpty(); RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);", "Queries"),
    ("ExportAuditLogsQuery", "byte[]", "Guid? UserId, AuditAction? Action, string? EntityType, DateTimeOffset? From, DateTimeOffset? To, string? Search",
     "ExportAuditLogsAsync(new AuditLogFilter(request.UserId, request.Action, request.EntityType, request.From, request.To, request.Search), ct)",
     "", "Queries"),
]
gen_module("Audit", "", "", audit_items)

# Settings
write("Settings/ISettingsAdministrationService.cs", """using EOP.Application.Administration.Common;
using EOP.Application.Administration.Settings.Models;
using EOP.Application.Common.Models;
using EOP.Domain.Administration.Enums;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.Settings;

public interface ISettingsAdministrationService
{
    Task<Result<PaginatedList<SettingListItemDto>>> GetSettingsAsync(PaginationRequest pagination, SettingCategory? category, CancellationToken cancellationToken = default);
    Task<Result<SettingDetailDto>> GetSettingByKeyAsync(SettingCategory category, string key, CancellationToken cancellationToken = default);
    Task<Result<Guid>> CreateSettingAsync(CreateSettingRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateSettingAsync(Guid settingId, UpdateSettingRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteSettingAsync(Guid settingId, CancellationToken cancellationToken = default);
}
""")

write("Settings/Models/SettingsDtos.cs", """using EOP.Domain.Administration.Enums;

namespace EOP.Application.Administration.Settings.Models;

public sealed record SettingListItemDto(Guid Id, SettingCategory Category, string Key, string Value);
public sealed record SettingDetailDto(Guid Id, SettingCategory Category, string Key, string Value);
public sealed record CreateSettingRequest(SettingCategory Category, string Key, string Value);
public sealed record UpdateSettingRequest(string Value);
""")

settings_items = [
    ("GetSettingsQuery", "PaginatedList<SettingListItemDto>", "int PageNumber, int PageSize, SettingCategory? Category",
     "GetSettingsAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.Category, ct)",
     "RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);", "Queries"),
    ("GetSettingByKeyQuery", "SettingDetailDto", "SettingCategory Category, string Key",
     "GetSettingByKeyAsync(request.Category, request.Key, ct)", "RuleFor(q => q.Key).NotEmpty();", "Queries"),
    ("CreateSettingCommand", "Guid", "SettingCategory Category, string Key, string Value",
     "CreateSettingAsync(new CreateSettingRequest(request.Category, request.Key, request.Value), ct)",
     "RuleFor(c => c.Key).NotEmpty();", "Commands"),
    ("UpdateSettingCommand", None, "Guid SettingId, string Value",
     "UpdateSettingAsync(request.SettingId, new UpdateSettingRequest(request.Value), ct)",
     "RuleFor(c => c.SettingId).NotEmpty();", "Commands"),
    ("DeleteSettingCommand", None, "Guid SettingId", "DeleteSettingAsync(request.SettingId, ct)",
     "RuleFor(c => c.SettingId).NotEmpty();", "Commands"),
]
gen_module("Settings", "", "", settings_items)

# Files
write("Files/IFileAdministrationService.cs", """using EOP.Application.Administration.Common;
using EOP.Application.Administration.Files.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.Files;

public interface IFileAdministrationService
{
    Task<Result<PaginatedList<FileListItemDto>>> GetFilesAsync(PaginationRequest pagination, Guid? folderId, string? search, CancellationToken cancellationToken = default);
    Task<Result<FileDetailDto>> GetFileByIdAsync(Guid fileId, CancellationToken cancellationToken = default);
    Task<Result<Guid>> UploadFileAsync(UploadFileRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteFileAsync(Guid fileId, CancellationToken cancellationToken = default);
    Task<Result<FileDownloadDto>> DownloadFileAsync(Guid fileId, int? version, CancellationToken cancellationToken = default);
    Task<Result<PaginatedList<FolderListItemDto>>> GetFoldersAsync(PaginationRequest pagination, Guid? parentFolderId, CancellationToken cancellationToken = default);
    Task<Result<Guid>> CreateFolderAsync(CreateFolderRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteFolderAsync(Guid folderId, CancellationToken cancellationToken = default);
    Task<Result> GrantFileAccessAsync(Guid fileId, GrantFileAccessRequest request, CancellationToken cancellationToken = default);
}
""")

write("Files/Models/FileDtos.cs", """namespace EOP.Application.Administration.Files.Models;

public sealed record FileListItemDto(Guid Id, string FileName, string ContentType, long SizeInBytes, int CurrentVersion, Guid? FolderId);
public sealed record FileDetailDto(Guid Id, string FileName, string ContentType, long SizeInBytes, int CurrentVersion, Guid? FolderId, IReadOnlyList<FileVersionDto> Versions);
public sealed record FileVersionDto(int VersionNumber, long SizeInBytes, DateTimeOffset CreatedAt, Guid CreatedByUserId);
public sealed record UploadFileRequest(string FileName, string ContentType, Stream Content, Guid? FolderId = null);
public sealed record FileDownloadDto(string FileName, string ContentType, Stream Content);
public sealed record FolderListItemDto(Guid Id, string Name, string Path, Guid? ParentFolderId);
public sealed record CreateFolderRequest(string Name, Guid? ParentFolderId = null);
public sealed record GrantFileAccessRequest(Guid? UserId, Guid? RoleId, string Permission);
""")

files_items = [
    ("GetFilesQuery", "PaginatedList<FileListItemDto>", "int PageNumber, int PageSize, Guid? FolderId, string? Search",
     "GetFilesAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.FolderId, request.Search, ct)",
     "RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);", "Queries"),
    ("GetFileByIdQuery", "FileDetailDto", "Guid FileId", "GetFileByIdAsync(request.FileId, ct)", "RuleFor(q => q.FileId).NotEmpty();", "Queries"),
    ("DeleteFileCommand", None, "Guid FileId", "DeleteFileAsync(request.FileId, ct)", "RuleFor(c => c.FileId).NotEmpty();", "Commands"),
    ("DownloadFileQuery", "FileDownloadDto", "Guid FileId, int? Version", "DownloadFileAsync(request.FileId, request.Version, ct)", "RuleFor(q => q.FileId).NotEmpty();", "Queries"),
    ("GetFoldersQuery", "PaginatedList<FolderListItemDto>", "int PageNumber, int PageSize, Guid? ParentFolderId",
     "GetFoldersAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.ParentFolderId, ct)",
     "RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);", "Queries"),
    ("CreateFolderCommand", "Guid", "string Name, Guid? ParentFolderId", "CreateFolderAsync(new CreateFolderRequest(request.Name, request.ParentFolderId), ct)",
     "RuleFor(c => c.Name).NotEmpty();", "Commands"),
    ("DeleteFolderCommand", None, "Guid FolderId", "DeleteFolderAsync(request.FolderId, ct)", "RuleFor(c => c.FolderId).NotEmpty();", "Commands"),
    ("GrantFileAccessCommand", None, "Guid FileId, Guid? UserId, Guid? RoleId, string Permission",
     "GrantFileAccessAsync(request.FileId, new GrantFileAccessRequest(request.UserId, request.RoleId, request.Permission), ct)",
     "RuleFor(c => c.FileId).NotEmpty(); RuleFor(c => c.Permission).NotEmpty();", "Commands"),
]
gen_module("Files", "", "", files_items)

# NotificationTemplates
write("NotificationTemplates/INotificationTemplateService.cs", """using EOP.Application.Administration.Common;
using EOP.Application.Administration.NotificationTemplates.Models;
using EOP.Application.Common.Models;
using EOP.Domain.Administration.Enums;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.NotificationTemplates;

public interface INotificationTemplateService
{
    Task<Result<PaginatedList<NotificationTemplateListItemDto>>> GetTemplatesAsync(PaginationRequest pagination, NotificationTemplateType? type, string? search, CancellationToken cancellationToken = default);
    Task<Result<NotificationTemplateDetailDto>> GetTemplateByIdAsync(Guid templateId, CancellationToken cancellationToken = default);
    Task<Result<Guid>> CreateTemplateAsync(CreateNotificationTemplateRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateTemplateAsync(Guid templateId, UpdateNotificationTemplateRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteTemplateAsync(Guid templateId, CancellationToken cancellationToken = default);
}
""")

write("NotificationTemplates/Models/NotificationTemplateDtos.cs", """using EOP.Domain.Administration.Enums;

namespace EOP.Application.Administration.NotificationTemplates.Models;

public sealed record NotificationTemplateListItemDto(Guid Id, NotificationTemplateType TemplateType, string Code, string Name, bool IsActive);
public sealed record NotificationTemplateDetailDto(Guid Id, NotificationTemplateType TemplateType, string Code, string Name, string Subject, string Body, bool IsActive);
public sealed record CreateNotificationTemplateRequest(NotificationTemplateType TemplateType, string Code, string Name, string Subject, string Body);
public sealed record UpdateNotificationTemplateRequest(string Name, string Subject, string Body, bool IsActive);
""")

nt_items = [
    ("GetNotificationTemplatesQuery", "PaginatedList<NotificationTemplateListItemDto>", "int PageNumber, int PageSize, NotificationTemplateType? Type, string? Search",
     "GetTemplatesAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.Type, request.Search, ct)",
     "RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);", "Queries"),
    ("GetNotificationTemplateByIdQuery", "NotificationTemplateDetailDto", "Guid TemplateId", "GetTemplateByIdAsync(request.TemplateId, ct)", "RuleFor(q => q.TemplateId).NotEmpty();", "Queries"),
    ("CreateNotificationTemplateCommand", "Guid", "NotificationTemplateType TemplateType, string Code, string Name, string Subject, string Body",
     "CreateTemplateAsync(new CreateNotificationTemplateRequest(request.TemplateType, request.Code, request.Name, request.Subject, request.Body), ct)",
     "RuleFor(c => c.Code).NotEmpty(); RuleFor(c => c.Name).NotEmpty();", "Commands"),
    ("UpdateNotificationTemplateCommand", None, "Guid TemplateId, string Name, string Subject, string Body, bool IsActive",
     "UpdateTemplateAsync(request.TemplateId, new UpdateNotificationTemplateRequest(request.Name, request.Subject, request.Body, request.IsActive), ct)",
     "RuleFor(c => c.TemplateId).NotEmpty(); RuleFor(c => c.Name).NotEmpty();", "Commands"),
    ("DeleteNotificationTemplateCommand", None, "Guid TemplateId", "DeleteTemplateAsync(request.TemplateId, ct)", "RuleFor(c => c.TemplateId).NotEmpty();", "Commands"),
]
gen_module("NotificationTemplates", "", "", nt_items)

# Dashboards
write("Dashboards/IDashboardAdministrationService.cs", """using EOP.Application.Administration.Dashboards.Models;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.Dashboards;

public interface IDashboardAdministrationService
{
    Task<Result<IReadOnlyList<DashboardListItemDto>>> GetDashboardsAsync(Guid? userId, CancellationToken cancellationToken = default);
    Task<Result<DashboardDetailDto>> GetDashboardByIdAsync(Guid dashboardId, CancellationToken cancellationToken = default);
    Task<Result<Guid>> CreateDashboardAsync(CreateDashboardRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateDashboardAsync(Guid dashboardId, UpdateDashboardRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteDashboardAsync(Guid dashboardId, CancellationToken cancellationToken = default);
    Task<Result<Guid>> AddWidgetAsync(Guid dashboardId, AddWidgetRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateWidgetAsync(Guid dashboardId, Guid widgetId, UpdateWidgetRequest request, CancellationToken cancellationToken = default);
    Task<Result> RemoveWidgetAsync(Guid dashboardId, Guid widgetId, CancellationToken cancellationToken = default);
}
""")

write("Dashboards/Models/DashboardDtos.cs", """namespace EOP.Application.Administration.Dashboards.Models;

public sealed record DashboardListItemDto(Guid Id, Guid UserId, string Name, bool IsDefault);
public sealed record DashboardDetailDto(Guid Id, Guid UserId, string Name, bool IsDefault, string LayoutJson, IReadOnlyList<WidgetDto> Widgets);
public sealed record WidgetDto(Guid Id, string WidgetType, string Title, string ConfigurationJson, int DisplayOrder);
public sealed record CreateDashboardRequest(Guid UserId, string Name, bool IsDefault = false, string? LayoutJson = null);
public sealed record UpdateDashboardRequest(string Name, bool IsDefault, string LayoutJson);
public sealed record AddWidgetRequest(string WidgetType, string Title, string ConfigurationJson, int DisplayOrder);
public sealed record UpdateWidgetRequest(string Title, string ConfigurationJson, int DisplayOrder);
""")

dash_items = [
    ("GetDashboardsQuery", "IReadOnlyList<DashboardListItemDto>", "Guid? UserId", "GetDashboardsAsync(request.UserId, ct)", "", "Queries"),
    ("GetDashboardByIdQuery", "DashboardDetailDto", "Guid DashboardId", "GetDashboardByIdAsync(request.DashboardId, ct)", "RuleFor(q => q.DashboardId).NotEmpty();", "Queries"),
    ("CreateDashboardCommand", "Guid", "Guid UserId, string Name, bool IsDefault, string? LayoutJson",
     "CreateDashboardAsync(new CreateDashboardRequest(request.UserId, request.Name, request.IsDefault, request.LayoutJson), ct)",
     "RuleFor(c => c.UserId).NotEmpty(); RuleFor(c => c.Name).NotEmpty();", "Commands"),
    ("UpdateDashboardCommand", None, "Guid DashboardId, string Name, bool IsDefault, string LayoutJson",
     "UpdateDashboardAsync(request.DashboardId, new UpdateDashboardRequest(request.Name, request.IsDefault, request.LayoutJson), ct)",
     "RuleFor(c => c.DashboardId).NotEmpty();", "Commands"),
    ("DeleteDashboardCommand", None, "Guid DashboardId", "DeleteDashboardAsync(request.DashboardId, ct)", "RuleFor(c => c.DashboardId).NotEmpty();", "Commands"),
    ("AddWidgetCommand", "Guid", "Guid DashboardId, string WidgetType, string Title, string ConfigurationJson, int DisplayOrder",
     "AddWidgetAsync(request.DashboardId, new AddWidgetRequest(request.WidgetType, request.Title, request.ConfigurationJson, request.DisplayOrder), ct)",
     "RuleFor(c => c.DashboardId).NotEmpty(); RuleFor(c => c.WidgetType).NotEmpty();", "Commands"),
    ("UpdateWidgetCommand", None, "Guid DashboardId, Guid WidgetId, string Title, string ConfigurationJson, int DisplayOrder",
     "UpdateWidgetAsync(request.DashboardId, request.WidgetId, new UpdateWidgetRequest(request.Title, request.ConfigurationJson, request.DisplayOrder), ct)",
     "RuleFor(c => c.DashboardId).NotEmpty(); RuleFor(c => c.WidgetId).NotEmpty();", "Commands"),
    ("RemoveWidgetCommand", None, "Guid DashboardId, Guid WidgetId", "RemoveWidgetAsync(request.DashboardId, request.WidgetId, ct)",
     "RuleFor(c => c.DashboardId).NotEmpty(); RuleFor(c => c.WidgetId).NotEmpty();", "Commands"),
]
gen_module("Dashboards", "", "", dash_items)

print("Audit, Settings, Files, Notifications, Dashboards done")
