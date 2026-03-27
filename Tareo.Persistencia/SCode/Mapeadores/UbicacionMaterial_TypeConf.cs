using Tareo.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Tareo.Persistencia.Mapeadores
{
    public class UbicacionMaterial_TypeConf : IEntityTypeConfiguration<UbicacionMaterial>
    {
        public void Configure(EntityTypeBuilder<UbicacionMaterial> builder)
        {
            builder.ToTable("UbicacionMaterial");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.ModosPermitidos).HasMaxLength(200).IsUnicode(false);
            builder.Property(e => e.ColorAcento).HasMaxLength(30).IsUnicode(false);
            builder.Property(e => e.Descripcion).HasMaxLength(200);

            builder.HasOne(e => e.UbicacionBalanza)
                .WithMany(u => u.UbicacionMateriales)
                .HasForeignKey(e => e.UbicacionBalanzaId);

            builder.HasOne(e => e.Material)
                .WithMany(m => m.UbicacionMateriales)
                .HasForeignKey(e => e.MaterialId);

            builder.HasIndex(e => new { e.UbicacionBalanzaId, e.MaterialId }).IsUnique();
        }
    }
}
