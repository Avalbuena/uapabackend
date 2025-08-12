using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Uapa.Test.Domain.Entities;

namespace Uapa.Test.Infrastructure.Persistence.Configurations
{
    public sealed class DomainTypeConfiguration : IEntityTypeConfiguration<DomainType>
    {
        public void Configure(EntityTypeBuilder<DomainType> builder)
        {
            builder.ToTable("PFT_TTIPO_DOMINIO");

            builder.HasKey(x => x.Id).HasName("PK_PFT_TTIPO_DOMINIO");
            builder.Property(x => x.Id).HasColumnName("TIDO_CODIGO");

            builder.Property(x => x.Name)
                .HasColumnName("TIDO_NOMBRE")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasColumnName("TIDO_DESCRIPCION")
                .HasMaxLength(250);

            builder.Property(x => x.IsActive)
                .HasColumnName("TIDO_ESTADO")
                .HasDefaultValue(true);

            builder.HasIndex(x => x.Name)
                .IsUnique()
                .HasDatabaseName("UX_TTIPO_DOMINIO_NOMBRE");
        }
    }

}
