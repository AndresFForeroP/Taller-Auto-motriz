using System;
using System.Runtime.InteropServices;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class EspecificacionesVehiculoConfiguration : IEntityTypeConfiguration<EspecificacionesVehiculo>
{
    public void Configure(EntityTypeBuilder<EspecificacionesVehiculo> builder)
    {
        builder.ToTable("especificacionesvehiculo");

        builder.HasKey(ev => ev.Id);

        builder.Property(ev => ev.VehiculoId)
            .HasColumnName("vehiculo_id")
            .IsRequired();

        builder.Property(ev => ev.Motor)
            .HasColumnName("motor")
            .HasMaxLength(100);

        builder.Property(ev => ev.Transmision)
            .HasColumnName("transmision")
            .HasMaxLength(50);

        builder.Property(ev => ev.Combustible)
            .HasColumnName("combustible")
            .HasMaxLength(50);

        builder.Property(ev => ev.Kilometraje)
            .HasColumnName("kilometraje")
            .HasColumnType("decimal(10,2)");

        builder.Property(ev => ev.Estado)
            .HasColumnName("estado")
            .HasMaxLength(50);

        builder.Property(ev => ev.Estado)
            .HasColumnName("estado")
            .HasMaxLength(50);

        // Relación con Vehiculo (One-to-One)
        builder.HasOne(ev => ev.Vehiculo)
            .WithOne(v => v.EspecificacionesVehiculo)
            .HasForeignKey<EspecificacionesVehiculo>(ev => ev.VehiculoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
