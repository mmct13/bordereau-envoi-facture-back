using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NumeroBordereaux.Application.Interfaces;
using NumeroBordereaux.Persistence.Data;
using NumeroBordereaux.Persistence.Repositories;

namespace NumeroBordereaux.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddScoped<IUtilisateurRepository, UtilisateurRepository>();
        return services;
    }
}
