using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class DetalleOrdenConfigurations : IEntityTypeConfiguration<DetalleOrden>
{
    public void Configure(EntityTypeBuilder<DetalleOrden> builder)
    {
        builder.ToTable("detalleorden");

        builder.HasKey(dto => dto.Id);

        builder.Property(dto => dto.Id_OrdenServicio)
            .HasColumnName("id_ordenservicio");

        builder.Property(dto => dto.Id_Repuesto)
            .HasColumnName("id_repuesto");

        builder.Property(dto => dto.Cantidad)
            .HasColumnName("cantidad")
            .IsRequired();

        builder.Property(dto => dto.Precio)
            .HasColumnName("precio")
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.HasOne(dto => dto.Repuesto)
            .WithMany(r => r.DetallesOrdenes)
            .HasForeignKey(dto => dto.Id_Repuesto)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(dto => dto.OrdenServicio)
            .WithMany(os => os.DetallesOrdenes)
            .HasForeignKey(dto => dto.Id_OrdenServicio)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
