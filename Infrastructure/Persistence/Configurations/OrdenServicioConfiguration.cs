using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class OrdenServicioConfiguration : IEntityTypeConfiguration<OrdenServicio>
{
    public void Configure(EntityTypeBuilder<OrdenServicio> builder)
    {
        builder.ToTable("ordenservicio");

        builder.HasKey(os => os.Id);

        builder.Property(os => os.ClienteId)
            .HasColumnName("cliente_id")
            .IsRequired();

        builder.Property(os => os.VehiculoId)
            .HasColumnName("vehiculo_id")
            .IsRequired();

        builder.Property(os => os.PersonalId)
            .HasColumnName("personal_id");

        builder.Property(os => os.TipoOrdenServicio)
            .HasColumnName("tipo_orden_servicio")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(os => os.Estado)
            .HasColumnName("estado")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(os => os.Descripcion)
            .HasColumnName("descripcion")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(os => os.FechaCreacion)
            .HasColumnName("fecha_creacion")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAdd()
            .IsRequired();

        builder.Property(os => os.FechaEstimadaEntrega)
            .HasColumnName("fecha_estimada_entrega")
            .HasColumnType("timestamp with time zone");

        builder.Property(os => os.FechaEntrega)
            .HasColumnName("fecha_entrega")
            .HasColumnType("timestamp with time zone");

        builder.Property(os => os.MontoEstimado)
            .HasColumnName("monto_estimado")
            .HasColumnType("decimal(10,2)");

        builder.Property(os => os.MontoFinal)
            .HasColumnName("monto_final")
            .HasColumnType("decimal(10,2)");

        builder.Property(os => os.Observaciones)
            .HasColumnName("observaciones")
            .HasMaxLength(1000);


        // Relaciones
        builder.HasOne(os => os.Cliente)
            .WithMany(c => c.OrdenesServicios)
            .HasForeignKey(os => os.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(os => os.Vehiculo)
            .WithMany(v => v.OrdenesServicios)
            .HasForeignKey(os => os.VehiculoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Comentado temporalmente hasta crear la tabla Personal
        // builder.HasOne(os => os.Personal)
        //     .WithMany(p => p.OrdenesServicios)
        //     .HasForeignKey(os => os.PersonalId)
        //     .OnDelete(DeleteBehavior.Restrict)
        //     .IsRequired(false);

        builder.HasMany(os => os.DetallesOrdenes)
            .WithOne(dto => dto.OrdenServicio)
            .HasForeignKey(dto => dto.Id_OrdenServicio)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(os => os.Factura)
            .WithOne(f => f.OrdenServicio)
            .HasForeignKey<Factura>(f => f.OrdenServicioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
