using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class PersonalConfiguration : IEntityTypeConfiguration<Personal>
{
    public void Configure(EntityTypeBuilder<Personal> builder)
    {
        builder.ToTable("personal");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.Rol)
            .HasColumnName("rol")
            .HasConversion<string>()
            .IsRequired();

        builder.OwnsOne(p => p.Correo, Email =>
            {
                Email.Property(n => n.Value)
                      .HasColumnName("correo")
                      .HasMaxLength(100)
                      .IsRequired();
                Email.HasIndex(n => n.Value)
                .IsUnique();
            });

        builder.Property(p => p.Contrasenia)
            .HasColumnName("contrasenia")
            .HasMaxLength(100)
            .IsRequired();


        builder.HasMany(p => p.Auditorias)
            .WithOne(a => a.Personal)
            .HasForeignKey(a => a.Id_Personal)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(p => p.OrdenesServicios)
            .WithOne(os => os.Personal)
            .HasForeignKey(os => os.Id_Personal)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
