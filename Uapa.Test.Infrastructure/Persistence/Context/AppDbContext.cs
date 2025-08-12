using Microsoft.EntityFrameworkCore;
using Uapa.Test.Domain.Entities;
using Uapa.Test.Infrastructure.Persistence.Configurations;

namespace Uapa.Test.Infrastructure.Persistence.Context
{
    public sealed class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        
        public DbSet<DomainType> DomainTypes => Set<DomainType>(); // PFT_TTIPO_DOMINIO
        public DbSet<Domain.Entities.Domain> Domains => Set<Domain.Entities.Domain>();             // PFT_TDOMINIO
        public DbSet<Place> Places => Set<Place>();                // PFT_TLUGAR

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
          
            modelBuilder.ApplyConfiguration(new DomainTypeConfiguration());
            modelBuilder.ApplyConfiguration(new DomainConfiguration());
            modelBuilder.ApplyConfiguration(new PlaceConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}
