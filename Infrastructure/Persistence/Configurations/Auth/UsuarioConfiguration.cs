using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities;

namespace Persistence.Configuration;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Nombre)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("nombre");
        
        builder.Property(e => e.Telefono)
            .IsRequired(false)
            .HasMaxLength(20)
            .HasColumnName("telefono");
        
        builder.Property(e => e.Password)
            .IsRequired(false)
            .HasMaxLength(255)
            .HasColumnName("contrasenia");
        
        builder.Property(e => e.Salario)
            .IsRequired(false)
            .HasColumnType("decimal(10,2)")
            .HasColumnName("salario");

        builder.OwnsOne(e => e.Email, nav =>
        {
            nav.Property(e => e.Value)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("email");
            
            nav.HasIndex(e => e.Value)
                .IsUnique()
                .HasDatabaseName("IX_Usuarios_Email_Unique");
        });
        
        builder.Property(e => e.RolId)
            .IsRequired()
            .HasColumnName("rol_id");
        
        builder.Property(e => e.Id_Direccion)
            .IsRequired(false)
            .HasColumnName("id_direccion");
        
        builder.Property(e => e.Id_Documento)
            .IsRequired(false)
            .HasColumnName("id_documento");
        
        builder.HasOne(e => e.Rol)
            .WithMany()
            .HasForeignKey(e => e.RolId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Usuarios_Roles");
        
        builder.HasOne(e => e.Direccion)
            .WithMany()
            .HasForeignKey(e => e.Id_Direccion)
            .OnDelete(DeleteBehavior.SetNull)
            .HasConstraintName("FK_Usuarios_Direcciones");
        
        builder.HasOne(e => e.Documento)
            .WithMany()
            .HasForeignKey(e => e.Id_Documento)
            .OnDelete(DeleteBehavior.SetNull)
            .HasConstraintName("FK_Usuarios_Documentos");
        
        builder.HasMany(e => e.RefreshTokens)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_RefreshTokens_Usuarios");
        
        builder.HasMany(e => e.OrdenesServicios)
            .WithOne()
            .OnDelete(DeleteBehavior.SetNull)
            .HasConstraintName("FK_OrdenesServicios_Usuarios");
        
        builder.HasMany(e => e.ClientesVehiculos)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_ClientesVehiculos_Usuarios");
        
        builder.HasMany(e => e.Auditorias)
            .WithOne()
            .OnDelete(DeleteBehavior.SetNull)
            .HasConstraintName("FK_Auditorias_Usuarios");
        
        builder.HasIndex(e => e.RolId)
            .HasDatabaseName("IX_Usuarios_RolId");
        
        builder.HasIndex(e => e.Id_Direccion)
            .HasDatabaseName("IX_Usuarios_IdDireccion");
        
        builder.HasIndex(e => e.Id_Documento)
            .HasDatabaseName("IX_Usuarios_IdDocumento");
        
        builder.Property(e => e.CreatedAt)
            .HasColumnName("fecha_creacion")
            .HasDefaultValueSql("GETUTCDATE()");
        
        builder.Property(e => e.UpdatedAt)
            .HasColumnName("fecha_actualizacion");
    }
}