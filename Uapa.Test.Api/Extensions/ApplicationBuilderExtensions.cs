using Microsoft.EntityFrameworkCore;
using Uapa.Test.Infrastructure.Persistence.Context;
using Uapa.Test.Infrastructure.Persistence.Seeds;

namespace Uapa.Test.Api.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static async Task MigrateAndSeedAsync(this IApplicationBuilder app, CancellationToken ct = default)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            var env = scope.ServiceProvider.GetRequiredService<IHostEnvironment>();

            await db.Database.MigrateAsync(ct);

            await DataSeeder.SeedCoreAsync(db, ct);

            var rel = config["Divipola:ExcelPath"];
            if (!string.IsNullOrWhiteSpace(rel))
            {
                var fullPath = Path.IsPathRooted(rel)
                    ? rel
                    : Path.Combine(env.ContentRootPath, rel.Replace('/', Path.DirectorySeparatorChar));

                await DataSeeder.SeedPlacesFromDivipolaAsync(db, fullPath, ct);
            }
        }
    }
}
