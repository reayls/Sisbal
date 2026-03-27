using Tareo.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Tareo.Persistencia.Mapeadores
{
    public class ConfiguracionSistema_TypeConf : IEntityTypeConfiguration<ConfiguracionSistema>
    {
        public void Configure(EntityTypeBuilder<ConfiguracionSistema> builder)
        {
            builder.ToTable("ConfiguracionSistema");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Categoria).HasMaxLength(30).IsRequired().IsUnicode(false);
            builder.Property(e => e.Clave).HasMaxLength(50).IsRequired().IsUnicode(false);
            builder.Property(e => e.Valor).HasMaxLength(500).IsRequired().IsUnicode(false);
            builder.Property(e => e.Tipo).HasMaxLength(20).IsUnicode(false).HasDefaultValue("string");
            builder.Property(e => e.Descripcion).HasMaxLength(200).IsUnicode(false);

            builder.HasIndex(e => e.Clave).IsUnique();
        }
    }
}
