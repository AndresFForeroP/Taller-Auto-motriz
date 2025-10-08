using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class DocumentoConfiguration : IEntityTypeConfiguration<Documento>
{
    public void Configure(EntityTypeBuilder<Documento> builder)
    {
        builder.ToTable("documento");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Numero)
            .HasColumnName("numero")
            .HasMaxLength(25)
            .IsRequired();

        builder.Property(d => d.TipoDocumento)
            .HasColumnName("tipo")
            .HasConversion<string>()
            .IsRequired();

        builder.HasOne(d => d.Cliente)
            .WithOne(c => c.Documento)
            .HasForeignKey<Cliente>(c => c.Id_Documento)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
