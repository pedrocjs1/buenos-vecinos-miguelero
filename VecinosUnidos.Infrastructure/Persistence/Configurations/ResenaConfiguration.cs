using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VecinosUnidos.Core.Models;

namespace VecinosUnidos.Infrastructure.Persistence.Configurations;

public class ResenaConfiguration : IEntityTypeConfiguration<Resena>
{
    public void Configure(EntityTypeBuilder<Resena> builder)
    {
        builder.ToTable("resenas");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Rating).IsRequired();

        builder.Property(r => r.Comentario)
            .HasMaxLength(1000);

        builder.Property(r => r.FechaCreacion).IsRequired();

        builder.HasOne(r => r.Autor)
            .WithMany(u => u.ResenasEscritas)
            .HasForeignKey(r => r.AutorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Destinatario)
            .WithMany(u => u.ResenasRecibidas)
            .HasForeignKey(r => r.DestinatarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Solicitud)
            .WithMany(s => s.Resenas)
            .HasForeignKey(r => r.SolicitudId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => r.DestinatarioId);
        builder.HasIndex(r => r.SolicitudId);
    }
}
