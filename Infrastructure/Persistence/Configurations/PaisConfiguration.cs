using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class PaisConfiguration : IEntityTypeConfiguration<Pais>
{
    public void Configure(EntityTypeBuilder<Pais> builder)
    {
        builder.ToTable("pais");

        builder.HasKey(d => d.Id);

        builder.Property(p => p.NombrePais)
            .HasColumnName("nombre_pais")
            .HasMaxLength(50)
            .IsRequired();
        
        builder.Property(p => p.Prefijo)
            .HasColumnName("prefijo")
            .HasMaxLength(25);

        builder.HasMany(p => p.Departamentos)
            .WithOne(d => d.Pais)
            .HasForeignKey(d => d.Id_Pais)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
