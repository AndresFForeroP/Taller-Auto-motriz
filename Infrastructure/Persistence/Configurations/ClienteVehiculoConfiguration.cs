using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ClienteVehiculoConfiguration : IEntityTypeConfiguration<ClienteVehiculo>
{
    public void Configure(EntityTypeBuilder<ClienteVehiculo> builder)
    {
        builder.ToTable("cliente_vehiculo");

        builder.HasKey(cv => cv.Id);

        builder.Property(cv => cv.Id_Cliente)
            .HasColumnName("id_cliente")
            .IsRequired();

        builder.Property(cv => cv.Id_Vehiculo)
            .HasColumnName("id_vehiculo")
            .IsRequired();

        // Relaciones
        builder.HasOne(cv => cv.Usuario)
            .WithMany(c => c.ClientesVehiculos)
            .HasForeignKey(cv => cv.Id_Cliente)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cv => cv.Vehiculo)
            .WithMany(v => v.ClientesVehiculos)
            .HasForeignKey(cv => cv.Id_Vehiculo)
            .OnDelete(DeleteBehavior.Restrict);
    }
}