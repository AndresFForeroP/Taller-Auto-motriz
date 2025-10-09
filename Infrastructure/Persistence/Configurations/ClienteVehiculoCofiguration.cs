using System;
using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ClienteVehiculoCofiguration : IEntityTypeConfiguration<ClienteVehiculo>
{
    public void Configure(EntityTypeBuilder<ClienteVehiculo> builder)
    {
        builder.ToTable("clientevehiculo");

        builder.HasKey(cv => cv.Id);

        builder.Property(cv => cv.Id_Cliente)
            .HasColumnName("id_cliente");

        builder.HasOne(cv => cv.Cliente)
            .WithMany(d => d.ClientesVehiculos)
            .HasForeignKey(c => c.Id_Cliente)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(cv => cv.Vin)
            .HasConversion<Vin>()
            .HasColumnName("vin")
            .HasMaxLength(17)
            .IsRequired();

        // Relación temporal - puede necesitar ajustes según el modelo final
        builder.HasOne(cv => cv.Cliente)
            .WithMany(c => c.ClientesVehiculos)
            .HasForeignKey(cv => cv.Id_Cliente)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

