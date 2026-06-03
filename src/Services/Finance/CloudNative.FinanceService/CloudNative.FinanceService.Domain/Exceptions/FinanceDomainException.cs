namespace CloudNative.FinanceService.Domain.Exceptions;

/// <summary>Thrown when a domain invariant is violated.</summary>
public sealed class FinanceDomainException(string message) : Exception(message);
