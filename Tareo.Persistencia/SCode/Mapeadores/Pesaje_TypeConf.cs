using Tareo.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Tareo.Persistencia.Mapeadores
{
    public class Pesaje_TypeConf : IEntityTypeConfiguration<Pesaje>
    {
        public void Configure(EntityTypeBuilder<Pesaje> builder)
        {
            builder.ToTable("Pesaje");
            builder.HasKey(e => e.Id);

            // CodigoPesaje: Identity auto-incremental
            builder.Property(e => e.CodigoPesaje)
                .UseIdentityColumn()
                .ValueGeneratedOnAdd();

            // Strings
            builder.Property(e => e.Modo).HasMaxLength(20).IsRequired().IsUnicode(false);
            builder.Property(e => e.TipoPesaje).HasMaxLength(20).IsRequired().IsUnicode(false);
            builder.Property(e => e.EstadoPesaje).HasMaxLength(20).IsRequired().IsUnicode(false)
                .HasDefaultValue("PENDIENTE");
            builder.Property(e => e.UsuarioPeso1).HasMaxLength(50).IsUnicode(false);
            builder.Property(e => e.UsuarioPeso2).HasMaxLength(50).IsUnicode(false);
            builder.Property(e => e.QRCode).HasMaxLength(500).IsUnicode(false);
            builder.Property(e => e.GuiaRemision).HasMaxLength(50).IsUnicode(false);
            builder.Property(e => e.RUCRemitente).HasMaxLength(11).IsUnicode(false);
            builder.Property(e => e.RazonSocial).HasMaxLength(200).IsUnicode(false);
            builder.Property(e => e.NumeroTicketImpreso).HasMaxLength(30).IsUnicode(false);

            // Decimales
            builder.Property(e => e.Peso1).HasColumnType("decimal(12,2)");
            builder.Property(e => e.Peso2).HasColumnType("decimal(12,2)");
            builder.Property(e => e.PesoNeto).HasColumnType("decimal(12,2)");

            // Relaciones
            builder.HasOne(e => e.UbicacionBalanza)
                .WithMany(u => u.Pesajes)
                .HasForeignKey(e => e.UbicacionBalanzaId);

            builder.HasOne(e => e.Material)
                .WithMany(m => m.Pesajes)
                .HasForeignKey(e => e.MaterialId);

            builder.HasOne(e => e.Conductor)
                .WithMany(c => c.Pesajes)
                .HasForeignKey(e => e.ConductorId);

            builder.HasOne(e => e.Vehiculo)
                .WithMany(v => v.Pesajes)
                .HasForeignKey(e => e.VehiculoId);

            builder.HasOne(e => e.PesajeDespacho)
                .WithMany()
                .HasForeignKey(e => e.PesajeDespachoId);

            // Índices
            builder.HasIndex(e => e.CodigoPesaje).IsUnique();
            builder.HasIndex(e => new { e.EstadoPesaje, e.MaterialId });
            builder.HasIndex(e => new { e.ConductorId, e.EstadoPesaje });
            builder.HasIndex(e => new { e.UbicacionBalanzaId, e.FECHA_CREACION });
            builder.HasIndex(e => new { e.MaterialId, e.FECHA_CREACION });
        }
    }
}
