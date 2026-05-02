using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VecinosUnidos.Core.Models;

namespace VecinosUnidos.Infrastructure.Persistence.Configurations;

public class SolicitudConfiguration : IEntityTypeConfiguration<Solicitud>
{
    public void Configure(EntityTypeBuilder<Solicitud> builder)
    {
        builder.ToTable("solicitudes");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Titulo)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(s => s.Descripcion)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(s => s.Latitud).IsRequired();
        builder.Property(s => s.Longitud).IsRequired();

        builder.Property(s => s.Estado)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(s => s.FechaCreacion).IsRequired();

        builder.HasOne(s => s.UsuarioSolicitante)
            .WithMany(u => u.SolicitudesCreadas)
            .HasForeignKey(s => s.UsuarioSolicitanteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.VoluntarioAsignado)
            .WithMany(u => u.SolicitudesAceptadas)
            .HasForeignKey(s => s.VoluntarioAsignadoId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);

        builder.HasIndex(s => s.Estado);
        builder.HasIndex(s => new { s.Latitud, s.Longitud });
    }
}
