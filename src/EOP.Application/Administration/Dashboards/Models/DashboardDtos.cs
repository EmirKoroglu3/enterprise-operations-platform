namespace EOP.Application.Administration.Dashboards.Models;

public sealed record DashboardListItemDto(Guid Id, Guid UserId, string Name, bool IsDefault);

public sealed record DashboardDetailDto(
    Guid Id, Guid UserId, string Name, bool IsDefault, string LayoutJson, IReadOnlyList<WidgetDto> Widgets);

public sealed record WidgetDto(Guid Id, string WidgetType, string Title, string ConfigurationJson, int DisplayOrder);

public sealed record CreateDashboardRequest(Guid UserId, string Name, bool IsDefault = false, string? LayoutJson = null);

public sealed record UpdateDashboardRequest(string Name, bool IsDefault, string LayoutJson);

public sealed record AddWidgetRequest(string WidgetType, string Title, string ConfigurationJson, int DisplayOrder);

public sealed record UpdateWidgetRequest(string Title, string ConfigurationJson, int DisplayOrder);
