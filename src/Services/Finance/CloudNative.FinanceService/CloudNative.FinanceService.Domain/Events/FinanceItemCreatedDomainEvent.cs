using CloudNative.FinanceService.Domain.ValueObjects;

namespace CloudNative.FinanceService.Domain.Events;

public record FinanceItemCreatedDomainEvent(string Name, Money Amount) : IDomainEvent;
