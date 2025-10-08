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

        builder.HasKey(ev => ev.Vin);
            builder.OwnsOne(ev => ev.Vin, vin =>
            {
                vin.Property(v => v.Value)
                    .HasColumnName("vin")
                    .HasMaxLength(17)
                    .IsRequired();
            });

        builder.Property(ev => ev.Id_Vehiculo)
            .HasColumnName("id_vehiculo");

        builder.Property(ev => ev.Matricula)
            .HasColumnName("matricula")
            .HasMaxLength(25)
            .IsRequired();

        builder.Property(ev => ev.Id_Vehiculo)
            .HasColumnName("id_vehiculo");

        builder.Property(ev => ev.Año)
            .HasColumnName("año");

        builder.Property(ev => ev.Kilometraje)
            .HasColumnName("kilometraje");

        builder.Property(ev => ev.Estado)
            .HasColumnName("estado")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasMany(ev => ev.ClientesVehiculos)
            .WithOne(cv => cv.EspecificacionesVehiculo)
            .HasForeignKey(cv => cv.Vin)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ev => ev.Vehiculo)
            .WithOne(v => v.EspecificacionesVehiculo)
            .HasForeignKey<EspecificacionesVehiculo>(ev => ev.Id_Vehiculo)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(ev => ev.OrdenesServicios)
            .WithOne(os => os.EspecificacionesVehiculo)
            .HasForeignKey(os => os.Vin)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
