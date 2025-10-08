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

        builder.Property(os => os.Id_Cliente)
            .HasColumnName("id_cliente")
            .IsRequired();

        builder.OwnsOne(os => os.Vin, vin =>
        {
            vin.Property(v => v.Value)
                .HasColumnName("vin")
                .HasMaxLength(17)
                .IsRequired();
        });

        builder.Property(os => os.Tipo)
            .HasColumnName("tipo")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(os => os.Id_Personal)
            .HasColumnName("id_personal")
            .IsRequired();

        builder.Property(os => os.EstadoOrdenServicio)
            .HasColumnName("estado")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(os => os.FechaIngreso)
            .HasColumnName("fecha_ingreso")
            .HasColumnType("datetime")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAdd()
            .IsRequired();


        builder.Property(os => os.FechaSalida)
            .HasColumnName("fecha_salida")
            .HasColumnType("datetime");

        builder.HasOne(os => os.EspecificacionesVehiculo)
            .WithMany(ev => ev.OrdenesServicios)
            .HasForeignKey(os => os.Vin)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(os => os.Cliente)
            .WithMany(c => c.OrdenesServicios)
            .HasForeignKey(os => os.Id_Cliente)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(os => os.DetallesOrdenes)
            .WithOne(dto => dto.OrdenServicio)
            .HasForeignKey(dto => dto.Id_OrdenServicio)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(os => os.Factura)
            .WithOne(f => f.OrdenServicio)
            .HasForeignKey<Factura>(f => f.Id_OrdenServicio)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(os => os.Personal)
            .WithMany(ev => ev.OrdenesServicios)
            .HasForeignKey(ev => ev.Id_Personal)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
