using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Uapa.Test.Infrastructure.Persistence.Configurations
{
    public sealed class DomainConfiguration : IEntityTypeConfiguration<Domain.Entities.Domain>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Domain> builder)
        {
            builder.ToTable("PFT_TDOMINIO");

            builder.HasKey(x => x.Id).HasName("PK_PFT_TDOMINIO");
            builder.Property(x => x.Id).HasColumnName("DOMI_CODIGO");

            builder.Property(x => x.DomainTypeId).HasColumnName("DOMI_TIPO_DOMINIO");
            builder.Property(x => x.ListCodeId).HasColumnName("DOMI_CODIGO_LISTA");
            builder.Property(x => x.Abbreviation)
                .HasColumnName("DOMI_ABREVIATURA")
                .HasMaxLength(50);
            builder.Property(x => x.Description)
                .HasColumnName("DOMI_DESCRIPCION")
                .HasMaxLength(250)
                .IsRequired();
            builder.Property(x => x.IsActive)
                .HasColumnName("DOMI_ESTADO")
                .HasDefaultValue(true);

            // FK: TDOMINIO → TTIPO_DOMINIO
            builder.HasOne(x => x.DomainType)
                .WithMany(t => t.Domains)
                .HasForeignKey(x => x.DomainTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TDOMINIO_TTIPO_DOMINIO");
        }
    }

}
