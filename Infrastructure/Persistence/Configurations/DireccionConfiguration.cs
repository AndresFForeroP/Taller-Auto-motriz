using System;
using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class DireccionConfiguration : IEntityTypeConfiguration<Direccion>
{
    public void Configure(EntityTypeBuilder<Direccion> builder)
    {
        builder.ToTable("direccion");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id_Ciudad)
            .HasColumnName("id_ciudad");

        builder.OwnsOne(d => d.NumeroDireccion, numBuilder =>
        {
            numBuilder.Property(n => n.Value)
                .HasColumnName("numero_direccion")
                .HasMaxLength(100)
                .IsRequired();
        });
        
        builder.Property(d => d.Description)
            .HasColumnName("descripcion")
            .HasColumnType("text");
            
        builder.HasOne(d => d.Ciudad)
            .WithMany(c => c.Direcciones)
            .HasForeignKey(d => d.Id_Ciudad)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.Usuario)
            .WithOne(c => c.Direccion)
            .HasForeignKey<Usuario>(c => c.Id_Direccion)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
