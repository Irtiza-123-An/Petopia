using Microsoft.Extensions.DependencyInjection;
using Petopia.BLL.Profiles;
using Petopia.BLL.Services;

namespace Petopia.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);
        services.AddScoped<AuthService>();
        services.AddScoped<ShelterService>();
        services.AddScoped<AdoptionService>();

        return services;
    }
}
