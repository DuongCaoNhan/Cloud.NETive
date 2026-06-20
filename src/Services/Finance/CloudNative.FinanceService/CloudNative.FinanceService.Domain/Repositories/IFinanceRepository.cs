using CloudNative.FinanceService.Domain.Entities;
using CloudNative.Core.Interfaces;

namespace CloudNative.FinanceService.Domain.Repositories;

/// <summary>Domain-specific repository interface — defined in Domain, implemented in Infrastructure.</summary>
public interface IFinanceRepository : IRepository<FinanceItem>
{
    Task<IReadOnlyList<FinanceItem>> GetActiveItemsAsync(CancellationToken ct = default);
}
