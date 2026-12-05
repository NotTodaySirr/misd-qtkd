namespace QTKD.Api.Exceptions;

public sealed class EntityNotFoundException(string entityName, Guid id)
    : Exception($"{entityName} with ID '{id}' was not found.");

public sealed class BusinessRuleException(string message)
    : Exception(message);

public sealed class DomainValidationException(IDictionary<string, string[]> errors, string? message = null)
    : Exception(message ?? "One or more validation errors occurred.")
{
    public DomainValidationException(string field, string error)
        : this(new Dictionary<string, string[]> { [field] = [error] })
    {
    }

    public IDictionary<string, string[]> Errors { get; } = errors;
}
