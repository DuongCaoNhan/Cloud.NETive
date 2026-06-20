namespace CloudNative.FinanceService.Domain.Events;

public record FinanceItemDeactivatedDomainEvent(int Id, string Name) : IDomainEvent;
