using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class VehiculoConfiguration : IEntityTypeConfiguration<Vehiculo>
{
    public void Configure(EntityTypeBuilder<Vehiculo> builder)
    {
         builder.ToTable("vehiculo");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.TipoVehiculo)
            .HasColumnName("tipo")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(v => v.Marca)
            .HasColumnName("marca")
            .HasMaxLength(50)
            .IsRequired();
        
        builder.Property(v => v.Modelo)
            .HasColumnName("modelo")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(v => v.Año)
            .HasColumnName("año")
            .IsRequired();

        builder.OwnsOne(v => v.Vin, vin =>
        {
            vin.Property(vn => vn.Value)
                .HasColumnName("vin")
                .HasMaxLength(17)
                .IsRequired();
        });

        builder.Property(v => v.Color)
            .HasColumnName("color")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(v => v.NumeroPlaca)
            .HasColumnName("numero_placa")
            .HasMaxLength(20);

        builder.HasIndex(v => v.Vin!.Value)
            .IsUnique();

        // Relaciones
        builder.HasOne(v => v.EspecificacionesVehiculo)
            .WithOne(ev => ev.Vehiculo)
            .HasForeignKey<EspecificacionesVehiculo>(ev => ev.VehiculoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(v => v.OrdenesServicios)
            .WithOne(os => os.Vehiculo)
            .HasForeignKey(os => os.VehiculoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(v => v.ClientesVehiculos)
            .WithOne()
            .HasForeignKey("VehiculoId")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
