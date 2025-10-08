using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class DepartamentoConfiguration : IEntityTypeConfiguration<Departamento>
{
    public void Configure(EntityTypeBuilder<Departamento> builder)
    {
        builder.ToTable("departamento");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id_Pais)
            .HasColumnName("id_pais");

        builder.Property(d => d.NombreDepartamento)
            .HasColumnName("nombre_departamento")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasOne(d => d.Pais)
            .WithMany(p => p.Departamentos)
            .HasForeignKey(d => d.Id_Pais)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(d => d.Ciudades)
            .WithOne(c => c.Departamento)
            .HasForeignKey(c => c.Id_Departamento)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
