using Microsoft.EntityFrameworkCore;
using CloudNative.FinanceService.Domain.Entities;

namespace CloudNative.FinanceService.Infrastructure.Persistence;

public class FinanceDbContext(DbContextOptions<FinanceDbContext> options) : DbContext(options)
{
    public DbSet<FinanceItem> Items => Set<FinanceItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("Finance");
        // Picks up all IEntityTypeConfiguration<T> classes in this assembly automatically
        builder.ApplyConfigurationsFromAssembly(typeof(FinanceDbContext).Assembly);
    }
}
