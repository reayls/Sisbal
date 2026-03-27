using Tareo.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Tareo.Persistencia.Mapeadores
{
    public class Conductor_TypeConf : IEntityTypeConfiguration<Conductor>
    {
        public void Configure(EntityTypeBuilder<Conductor> builder)
        {
            builder.ToTable("Conductor");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.DNI).HasMaxLength(15).IsRequired().IsUnicode(false);
            builder.Property(e => e.Nombre).HasMaxLength(100).IsRequired().IsUnicode(false);
            builder.Property(e => e.Empresa).HasMaxLength(150).IsUnicode(false);
            builder.Property(e => e.Telefono).HasMaxLength(20).IsUnicode(false);

            builder.HasIndex(e => e.DNI).IsUnique();
        }
    }
}
