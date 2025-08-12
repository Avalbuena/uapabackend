using Uapa.Test.Infrastructure.Persistence.DependencyInjection;

namespace Uapa.Test.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAppServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddInfrastructurePersistence(config); 
           

            return services;
        }
    }
}
