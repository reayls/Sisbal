using Tareo.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Tareo.Persistencia.Mapeadores
{
    public class ConfiguracionMaterial_TypeConf : IEntityTypeConfiguration<ConfiguracionMaterial>
    {
        public void Configure(EntityTypeBuilder<ConfiguracionMaterial> builder)
        {
            builder.ToTable("ConfiguracionMaterial");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Clave).HasMaxLength(50).IsRequired().IsUnicode(false);
            builder.Property(e => e.Valor).HasMaxLength(200).IsRequired().IsUnicode(false);
            builder.Property(e => e.Tipo).HasMaxLength(20).IsUnicode(false).HasDefaultValue("string");
            builder.Property(e => e.Descripcion).HasMaxLength(200).IsUnicode(false);
            builder.Property(e => e.MensajeAlerta).HasMaxLength(400).IsUnicode(false);

            builder.HasOne(e => e.Material)
                .WithMany(m => m.Configuraciones)
                .HasForeignKey(e => e.MaterialId);

            builder.HasIndex(e => new { e.MaterialId, e.Clave }).IsUnique();
        }
    }
}
