using EOP.Domain.Administration.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Administration.Entities;

public class NotificationTemplate : TenantEntity
{
    private NotificationTemplate()
    {
    }

    public NotificationTemplateType TemplateType { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Subject { get; private set; } = string.Empty;

    public string Body { get; private set; } = string.Empty;

    public bool IsActive { get; private set; } = true;

    public static NotificationTemplate Create(
        Guid tenantId,
        NotificationTemplateType templateType,
        string code,
        string name,
        string subject,
        string body,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Template code and name are required.");
        }

        var template = new NotificationTemplate
        {
            Id = Guid.NewGuid(),
            TemplateType = templateType,
            Code = code.Trim().ToLowerInvariant(),
            Name = name.Trim(),
            Subject = subject.Trim(),
            Body = body
        };

        template.AssignTenant(tenantId);
        template.MarkAsCreated(createdById, createdAt);

        return template;
    }

    public void Update(string name, string subject, string body, bool isActive, Guid userId, DateTimeOffset timestamp)
    {
        Name = name.Trim();
        Subject = subject.Trim();
        Body = body;
        IsActive = isActive;
        MarkAsUpdated(userId, timestamp);
    }
}
