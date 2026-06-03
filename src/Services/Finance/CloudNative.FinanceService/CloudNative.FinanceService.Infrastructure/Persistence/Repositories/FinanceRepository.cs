using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using CloudNative.FinanceService.Domain.Entities;
using CloudNative.FinanceService.Domain.Repositories;
using CloudNative.FinanceService.Infrastructure.Persistence;

namespace CloudNative.FinanceService.Infrastructure.Persistence.Repositories;

/// <summary>
/// Concrete repository — lives in Infrastructure.
/// Application layer only depends on IFinanceRepository (Domain interface).
/// </summary>
public sealed class FinanceRepository(FinanceDbContext context) : IFinanceRepository
{
    public async Task<FinanceItem?> GetByIdAsync(int id, CancellationToken ct = default)
        => await context.Items.FindAsync([id], ct);

    public async Task<IReadOnlyList<FinanceItem>> ListAllAsync(CancellationToken ct = default)
        => await context.Items.ToListAsync(ct);

    public async Task<IReadOnlyList<FinanceItem>> ListAsync(
        Expression<Func<FinanceItem, bool>> predicate, CancellationToken ct = default)
        => await context.Items.Where(predicate).ToListAsync(ct);

    public async Task<FinanceItem> AddAsync(FinanceItem entity, CancellationToken ct = default)
    {
        context.Items.Add(entity);
        await context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateAsync(FinanceItem entity, CancellationToken ct = default)
    {
        context.Items.Update(entity);
        await context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(FinanceItem entity, CancellationToken ct = default)
    {
        context.Items.Remove(entity);
        await context.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<FinanceItem>> GetActiveItemsAsync(CancellationToken ct = default)
        => await context.Items
            .Where(x => x.Status == AccountItemStatus.Active)
            .ToListAsync(ct);
}
