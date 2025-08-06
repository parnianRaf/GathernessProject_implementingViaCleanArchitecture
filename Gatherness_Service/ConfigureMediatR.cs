using Microsoft.Extensions.DependencyInjection;

namespace Gatherness_Service;

public static class ConfigureMediatR
{
    public static IServiceCollection ConfigureAppLayer(this IServiceCollection services)
    {
        services.AddMediatR(configuration => configuration.RegisterServicesFromAssemblies(typeof(GatheringGather).Assembly));
        return services;
    }
    
}