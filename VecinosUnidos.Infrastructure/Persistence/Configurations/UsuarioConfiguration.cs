using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VecinosUnidos.Core.Models;

namespace VecinosUnidos.Infrastructure.Persistence.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuarios");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(u => u.Email).IsUnique();

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(u => u.Telefono)
            .HasMaxLength(30);

        builder.Property(u => u.Rol)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(u => u.FechaRegistro)
            .IsRequired();

        builder.Property(u => u.PromedioReputacion)
            .HasDefaultValue(0d);
    }
}
