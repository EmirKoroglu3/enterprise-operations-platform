using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Administration.Entities;

public class UserDashboard : TenantEntity
{
    private readonly List<DashboardWidget> _widgets = [];

    private UserDashboard()
    {
    }

    public Guid UserId { get; private set; }

    public string Name { get; private set; } = "Default";

    public bool IsDefault { get; private set; } = true;

    public string LayoutJson { get; private set; } = "[]";

    public IReadOnlyCollection<DashboardWidget> Widgets => _widgets.AsReadOnly();

    public static UserDashboard Create(
        Guid tenantId,
        Guid userId,
        string name,
        Guid createdById,
        DateTimeOffset createdAt,
        bool isDefault = true,
        string? layoutJson = null)
    {
        var dashboard = new UserDashboard
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name.Trim(),
            IsDefault = isDefault,
            LayoutJson = string.IsNullOrWhiteSpace(layoutJson) ? "[]" : layoutJson
        };

        dashboard.AssignTenant(tenantId);
        dashboard.MarkAsCreated(createdById, createdAt);

        return dashboard;
    }

    public void UpdateLayout(string layoutJson, Guid userId, DateTimeOffset timestamp)
    {
        LayoutJson = layoutJson;
        MarkAsUpdated(userId, timestamp);
    }

    public DashboardWidget AddWidget(
        string widgetType,
        string title,
        string configurationJson,
        int order,
        Guid userId,
        DateTimeOffset timestamp)
    {
        var widget = DashboardWidget.Create(Id, TenantId, widgetType, title, configurationJson, order);
        _widgets.Add(widget);
        MarkAsUpdated(userId, timestamp);

        return widget;
    }
}

public class DashboardWidget : BaseEntity
{
    private DashboardWidget()
    {
    }

    public Guid DashboardId { get; private set; }

    public Guid TenantId { get; private set; }

    public string WidgetType { get; private set; } = string.Empty;

    public string Title { get; private set; } = string.Empty;

    public string ConfigurationJson { get; private set; } = "{}";

    public int DisplayOrder { get; private set; }

    public bool IsPinned { get; private set; }

    public bool IsHidden { get; private set; }

    public int Width { get; private set; } = 4;

    public int Height { get; private set; } = 2;

    public int LayoutX { get; private set; }

    public int LayoutY { get; private set; }

    public static DashboardWidget Create(
        Guid dashboardId,
        Guid tenantId,
        string widgetType,
        string title,
        string configurationJson,
        int displayOrder)
    {
        if (string.IsNullOrWhiteSpace(widgetType))
        {
            throw new DomainException("Widget type is required.");
        }

        return new DashboardWidget
        {
            Id = Guid.NewGuid(),
            DashboardId = dashboardId,
            TenantId = tenantId,
            WidgetType = widgetType.Trim().ToLowerInvariant(),
            Title = title.Trim(),
            ConfigurationJson = configurationJson,
            DisplayOrder = displayOrder
        };
    }

    public void Update(string title, string configurationJson, int displayOrder)
    {
        Title = title.Trim();
        ConfigurationJson = configurationJson;
        DisplayOrder = displayOrder;
    }

    public void UpdateLayout(
        string title, string configurationJson, int displayOrder,
        bool isPinned, bool isHidden, int width, int height, int layoutX, int layoutY)
    {
        Title = title.Trim();
        ConfigurationJson = configurationJson;
        DisplayOrder = displayOrder;
        IsPinned = isPinned;
        IsHidden = isHidden;
        Width = width;
        Height = height;
        LayoutX = layoutX;
        LayoutY = layoutY;
    }
}
