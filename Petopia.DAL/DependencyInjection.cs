using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Petopia.DAL.EF;
using Petopia.DAL.Repositories;

namespace Petopia.DAL;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }
}
