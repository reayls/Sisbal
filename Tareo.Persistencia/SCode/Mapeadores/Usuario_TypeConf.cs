namespace Tareo.Persistencia.Mapeadores
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Tareo.Dominio.Entidades;

    public class Usuario_TypeConf : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("Usuario");
            builder.HasKey(x => x.Id);
            
            builder.Property(x => x.Username).HasMaxLength(50).IsRequired();
            builder.HasIndex(x => x.Username).IsUnique();
            
            builder.Property(x => x.PasswordHash).HasMaxLength(255).IsRequired();
            builder.Property(x => x.NombreCompleto).HasMaxLength(150);
            builder.Property(x => x.Roles).HasMaxLength(100);
            
        }
    }
}
