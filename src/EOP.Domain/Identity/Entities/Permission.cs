using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Identity.Entities;

public class Permission : BaseEntity
{
    private Permission()
    {
    }

    public string Code { get; private set; } = string.Empty;

    public string Module { get; private set; } = string.Empty;

    public string Resource { get; private set; } = string.Empty;

    public string Action { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public string Category { get; private set; } = string.Empty;

    public static Permission Create(
        Guid id,
        string code,
        string module,
        string resource,
        string action,
        string description,
        string? category = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Permission code is required.");
        }

        return new Permission
        {
            Id = id,
            Code = code.Trim().ToLowerInvariant(),
            Module = module.Trim().ToLowerInvariant(),
            Resource = resource.Trim().ToLowerInvariant(),
            Action = action.Trim().ToLowerInvariant(),
            Description = description.Trim(),
            Category = (category ?? module).Trim().ToLowerInvariant()
        };
    }
}
