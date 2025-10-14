using System;
using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("cliente");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(100)
            .IsRequired();

        builder.OwnsOne(c => c.Email, emailBuilder =>
            {
                emailBuilder.Property(e => e.Value)
                      .HasColumnName("correo")
                      .HasMaxLength(100)
                      .IsRequired();
            });

        builder.Property(c => c.Contrasenia)
            .HasColumnName("contrasenia")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.Telefono)
            .HasColumnName("telefono")
            .HasMaxLength(50);

        builder.Property(c => c.Id_Direccion)
            .HasColumnName("id_direccion");

        builder.Property(c => c.Id_Documento)
            .HasColumnName("id_documento");

        builder.Property(c => c.FechaRegistro)
            .HasColumnName("fecha_registro")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne(c => c.Documento)
            .WithOne(d => d.Cliente)
            .HasForeignKey<Cliente>(c => c.Id_Documento)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.OrdenesServicios)
            .WithOne(os => os.Cliente)
            .HasForeignKey(os => os.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.ClientesVehiculos)
            .WithOne(cv => cv.Cliente)
            .HasForeignKey(cv => cv.Id_Cliente)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Direccion)
            .WithOne(d => d.Cliente)
            .HasForeignKey<Cliente>(c => c.Id_Direccion)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
