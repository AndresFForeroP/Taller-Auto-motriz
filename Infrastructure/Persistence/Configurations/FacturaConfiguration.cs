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

        builder.Property(f => f.ManoObra)
            .HasColumnName("mano_obra")
            .IsRequired();

        builder.Property(f => f.Id_OrdenServicio)
            .HasColumnName("id_ordenservicio")
            .IsRequired();

        builder.Property(f => f.MontoTotal)
            .HasColumnName("monto_total")
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(f => f.FechaEmision)
            .HasColumnName("fecha_emision")
            .HasColumnType("datetime")
            .IsRequired();

        builder.HasOne(f => f.OrdenServicio)
            .WithOne(os => os.Factura)
            .HasForeignKey<Factura>(f => f.Id_OrdenServicio)
            .OnDelete(DeleteBehavior.Cascade);

    }
}
