using Tareo.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Tareo.Persistencia.Mapeadores
{
    public class UbicacionBalanza_TypeConf : IEntityTypeConfiguration<UbicacionBalanza>
    {
        public void Configure(EntityTypeBuilder<UbicacionBalanza> builder)
        {
            builder.ToTable("UbicacionBalanza");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Codigo).HasMaxLength(20).IsRequired().IsUnicode(false);
            builder.Property(e => e.Nombre).HasMaxLength(100).IsRequired().IsUnicode(false);
            builder.Property(e => e.Ubicacion).HasMaxLength(200).IsUnicode(false);

            builder.HasIndex(e => e.Codigo).IsUnique();
        }
    }
}
