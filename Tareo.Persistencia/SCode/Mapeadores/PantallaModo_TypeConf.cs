using Tareo.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Tareo.Persistencia.Mapeadores
{
    public class PantallaModo_TypeConf : IEntityTypeConfiguration<PantallaModo>
    {
        public void Configure(EntityTypeBuilder<PantallaModo> builder)
        {
            builder.ToTable("PantallaModo");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Modo).HasMaxLength(50).IsUnicode(false).IsRequired();
            builder.Property(e => e.Label).HasMaxLength(100);
            builder.Property(e => e.Sublabel).HasMaxLength(100);
            builder.Property(e => e.Icono).HasMaxLength(50).IsUnicode(false);
            builder.Property(e => e.Color).HasMaxLength(30).IsUnicode(false);
            builder.Property(e => e.TipoPesaje).HasMaxLength(20).IsUnicode(false);
            builder.Property(e => e.Pesaje1Label).HasMaxLength(100);
            builder.Property(e => e.Pesaje2Label).HasMaxLength(100);
            builder.Property(e => e.MetodoRecepcion).HasMaxLength(30).IsUnicode(false);
            builder.Property(e => e.PaginaTitulo).HasMaxLength(100);
            builder.Property(e => e.PaginaSubtitulo).HasMaxLength(100);

            builder.HasOne(e => e.UbicacionMaterial)
                .WithMany(um => um.PantallasModo)
                .HasForeignKey(e => e.UbicacionMaterialId);

            builder.HasIndex(e => new { e.UbicacionMaterialId, e.Modo });
        }
    }
}
