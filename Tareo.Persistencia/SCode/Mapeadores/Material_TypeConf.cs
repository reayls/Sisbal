using Tareo.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Tareo.Persistencia.Mapeadores
{
    public class Material_TypeConf : IEntityTypeConfiguration<Material>
    {
        public void Configure(EntityTypeBuilder<Material> builder)
        {
            builder.ToTable("Material");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Codigo).HasMaxLength(30).IsRequired().IsUnicode(false);
            builder.Property(e => e.Nombre).HasMaxLength(100).IsRequired().IsUnicode(false);
            builder.Property(e => e.Descripcion).HasMaxLength(200).IsUnicode(false);
            builder.Property(e => e.Icono).HasMaxLength(50).IsUnicode(false);

            builder.HasIndex(e => e.Codigo).IsUnique();
        }
    }
}
