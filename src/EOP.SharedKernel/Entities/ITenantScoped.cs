namespace EOP.SharedKernel.Entities;

public interface ITenantScoped
{
    Guid TenantId { get; }
}
