using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class FacturaConfiguration : IEntityTypeConfiguration<Factura>
{
    public void Configure(EntityTypeBuilder<Factura> builder)
    {
        builder.ToTable("factura");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.OrdenServicioId)
            .HasColumnName("orden_servicio_id")
            .IsRequired();

        builder.Property(f => f.Numero)
            .HasColumnName("numero")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(f => f.MontoTotal)
            .HasColumnName("monto_total")
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(f => f.Iva)
            .HasColumnName("iva")
            .HasColumnType("decimal(10,2)");

        builder.Property(f => f.FechaEmision)
            .HasColumnName("fecha_emision")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(f => f.Observaciones)
            .HasColumnName("observaciones")
            .HasMaxLength(500);

        builder.HasIndex(f => f.Numero)
            .IsUnique();

        builder.HasOne(f => f.OrdenServicio)
            .WithOne(os => os.Factura)
            .HasForeignKey<Factura>(f => f.OrdenServicioId)
            .OnDelete(DeleteBehavior.Cascade);

    }
}
