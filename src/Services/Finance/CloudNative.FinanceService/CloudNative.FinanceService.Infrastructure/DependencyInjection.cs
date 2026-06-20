using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CloudNative.FinanceService.Domain.Repositories;
using CloudNative.FinanceService.Infrastructure.Persistence;
using CloudNative.FinanceService.Infrastructure.Persistence.Repositories;

namespace CloudNative.FinanceService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<FinanceDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("FinanceDb"),
                sql => sql.MigrationsAssembly(typeof(FinanceDbContext).Assembly.FullName)));

        services.AddScoped<IFinanceRepository, FinanceRepository>();
        return services;
    }
}
