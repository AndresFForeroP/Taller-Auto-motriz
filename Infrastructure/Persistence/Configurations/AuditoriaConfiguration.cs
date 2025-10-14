using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class AuditoriaConfiguration : IEntityTypeConfiguration<Auditoria>
{
    public void Configure(EntityTypeBuilder<Auditoria> builder)
    {
        builder.ToTable("auditoria");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.EntidadAfectada)
            .HasColumnName("entidad_afectada")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(a => a.TipoAccion)
                   .HasColumnName("tipo_accion")
                   .HasConversion<string>()
                   .IsRequired();

        builder.Property(a => a.Id_Personal)
            .HasColumnName("id_personal");

        builder.Property(a => a.MarcaTiempo)
            .HasColumnName("marca_tiempo")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(a => a.Detalle)
            .HasColumnName("detalle")
            .HasColumnType("text");

        builder.HasOne(p => p.Personal)
            .WithMany(a => a.Auditorias)
            .HasForeignKey(a => a.Id_Personal)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
