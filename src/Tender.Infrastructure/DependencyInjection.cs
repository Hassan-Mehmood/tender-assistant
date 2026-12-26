using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Tender.Infrastructure.Data;

namespace Tender.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registers everything that talks to the outside world. For now, only the database.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Read inside the callback so the app reports a missing setting only when the database is used.
        services.AddDbContext<TenderDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("TenderDb")
                ?? throw new InvalidOperationException(
                    "The database connection 'TenderDb' is not set. Run scripts/setup-local.ps1 first.");

            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure());
        });

        return services;
    }
}
