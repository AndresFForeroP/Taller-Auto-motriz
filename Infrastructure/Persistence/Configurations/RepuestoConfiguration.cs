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

        builder.Property(r => r.CodigoRepuesto)
            .HasColumnName("codigo_repuesto")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(r => r.StockMinimo)
            .HasColumnName("stock_minimo")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(r => r.StockActual)
            .HasColumnName("stock_actual")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(r => r.Marca)
            .HasColumnName("marca")
            .HasMaxLength(100);

        builder.Property(r => r.Modelo)
            .HasColumnName("modelo")
            .HasMaxLength(100);

        builder.Property(r => r.Categoria)
            .HasColumnName("categoria")
            .HasMaxLength(100);

        builder.HasIndex(r => r.CodigoRepuesto)
            .IsUnique();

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
