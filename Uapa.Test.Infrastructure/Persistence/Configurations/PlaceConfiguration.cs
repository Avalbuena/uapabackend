using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Uapa.Test.Domain.Entities;

namespace Uapa.Test.Infrastructure.Persistence.Configurations
{
    public sealed class PlaceConfiguration : IEntityTypeConfiguration<Place>
    {
        public void Configure(EntityTypeBuilder<Place> builder)
        {
            builder.ToTable("PFT_TLUGAR");

            builder.HasKey(x => x.Id).HasName("PK_PFT_TLUGAR");
            builder.Property(x => x.Id).HasColumnName("LUGA_CODIGO");

            builder.Property(x => x.ListDomainId).HasColumnName("LUGA_CODIGO_LISTA");
            builder.Property(x => x.PlaceTypeDomainId).HasColumnName("LUGA_TIPO_LUGAR");
            builder.Property(x => x.ParentPlaceId).HasColumnName("LUGA_DEPENDE");

            builder.Property(x => x.Code)
                   .HasColumnName("LUGA_CODIGO_LUGAR")
                   .HasMaxLength(10)  
                   .IsRequired();

            builder.Property(x => x.Description)
                   .HasColumnName("LUGA_DESCRIPCION")
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(x => x.IsActive)
                   .HasColumnName("LUGA_ESTADO")
                   .HasDefaultValue(true);

            // FKs a PFT_TDOMINIO
            builder.HasOne(x => x.ListDomain)
                   .WithMany(d => d.PlacesByList)
                   .HasForeignKey(x => x.ListDomainId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_TLUGAR_TDOMINIO_LISTA");

            builder.HasOne(x => x.PlaceTypeDomain)
                   .WithMany(d => d.PlacesByType)
                   .HasForeignKey(x => x.PlaceTypeDomainId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_TLUGAR_TDOMINIO_TIPO");

           
            builder.HasOne(x => x.ParentPlace)
                   .WithMany(p => p.Children)
                   .HasForeignKey(x => x.ParentPlaceId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_TLUGAR_TLUGAR_DEPENDE");
        }
    }

}
