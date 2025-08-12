using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Uapa.Test.Application.Application.Interfaces;
using Uapa.Test.Application.Application.Security;
using Uapa.Test.Infrastructure.Persistence.Context;
using Uapa.Test.Infrastructure.Repositories;
using Uapa.Test.Infrastructure.Services;

namespace Uapa.Test.Infrastructure.Persistence.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructurePersistence(this IServiceCollection services, IConfiguration configuration)
        {


            services.AddScoped<ILugarReadRepository, LugarReadRepository>();
            services.AddScoped<IJwtTokenService,JwtTokenService>();



            var cs = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("No se encuentra la cadena de conexión 'DefaultConnection'.");

            services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(cs));

            return services;
        }
    }
}
