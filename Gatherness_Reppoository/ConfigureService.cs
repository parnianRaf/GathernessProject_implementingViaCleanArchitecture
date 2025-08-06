using Contracts;
using DataBaseConnection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Gatherness_Reppoository;

public static class ConfigureService
{
    public static IServiceCollection ConfigurePersistanceServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<DataDbContext>(opt => opt.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        services.AddScoped<IUnitOfWorks, UnitOfWorks>();
        services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
        
        return services;
    }
}