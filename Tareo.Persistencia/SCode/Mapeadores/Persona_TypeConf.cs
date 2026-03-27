using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tareo.Dominio.Entidades;

namespace Tareo.Persistencia.Mapeadores
{
    public class Persona_TypeConf : IEntityTypeConfiguration<Persona>
    {
        public void Configure(EntityTypeBuilder<Persona> builder)
        {
            builder.ToTable("Persona");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Dni).IsRequired().HasMaxLength(15);
            builder.Property(p => p.NombreCompleto).IsRequired().HasMaxLength(200);
            builder.Property(p => p.RowVersion).IsRowVersion().IsConcurrencyToken(true);
        }
    }
}
