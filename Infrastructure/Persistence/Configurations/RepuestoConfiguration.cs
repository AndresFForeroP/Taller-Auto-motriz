using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class RepuestoConfiguration : IEntityTypeConfiguration<Repuesto>
{
    public void Configure(EntityTypeBuilder<Repuesto> builder)
    {
        builder.ToTable("repuesto");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(r => r.Descripcion)
            .HasColumnName("descripcion")
            .HasColumnType("text");

        builder.Property(r => r.Stock)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(r => r.Precio)
            .HasColumnName("precio")
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.HasMany(r => r.DetallesOrdenes)
            .WithOne(dto => dto.Repuesto)
            .HasForeignKey(dto => dto.Id_Repuesto)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
