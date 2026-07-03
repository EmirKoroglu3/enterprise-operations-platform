namespace EOP.SharedKernel.Exceptions;

public class ConcurrencyException : DomainException
{
    public ConcurrencyException(string message) : base(message)
    {
    }

    public ConcurrencyException(string entityName, object key)
        : base($"A concurrency conflict occurred for {entityName} with key '{key}'.")
    {
        EntityName = entityName;
        Key = key;
    }

    public string? EntityName { get; }

    public object? Key { get; }
}
