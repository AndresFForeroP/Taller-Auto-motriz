using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class CiudadConfiguration : IEntityTypeConfiguration<Ciudad>
{
    public void Configure(EntityTypeBuilder<Ciudad> builder)
    {
        builder.ToTable("ciudad");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id_Departamento)
            .HasColumnName("id_departamento");

        builder.Property(c => c.NombreCiudad)
            .HasColumnName("nombre_ciudad")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasMany(d => d.Direcciones)
            .WithOne(c => c.Ciudad)
            .HasForeignKey(d => d.Id_Ciudad)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
