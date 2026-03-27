using Tareo.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Tareo.Persistencia.Mapeadores
{
    public class Vehiculo_TypeConf : IEntityTypeConfiguration<Vehiculo>
    {
        public void Configure(EntityTypeBuilder<Vehiculo> builder)
        {
            builder.ToTable("Vehiculo");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Placa).HasMaxLength(10).IsRequired().IsUnicode(false);
            builder.Property(e => e.PlacaCarreta).HasMaxLength(10).IsUnicode(false);
            builder.Property(e => e.Tipo).HasMaxLength(30).IsUnicode(false);
            builder.Property(e => e.TaraReferencia).HasColumnType("decimal(12,2)");
            builder.Property(e => e.PesoBrutoMax).HasColumnType("decimal(12,2)");

            builder.HasIndex(e => e.Placa).IsUnique();
        }
    }
}
