using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Watchtower.Infrastructure.Persistence;
using Watchtower.Application.Common.Interfaces;
using Watchtower.Infrastructure.Security;
using Watchtower.Infrastructure.Persistence.Repositories;

namespace Watchtower.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<WatchtowerDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddSingleton<IPasswordHasher, IdentityPasswordHasher>();
        services.AddScoped<IAppUserRepository, AppUserRepository>();

        return services;
    }
}