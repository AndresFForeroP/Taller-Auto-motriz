using System;
using Domain.Entities;
using Domain.Entities.Auth;
using Infrastructure.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // Entidades de Autenticación
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Rol> Rols => Set<Rol>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    // Entidades del Taller
    public DbSet<Auditoria> Auditorias => Set<Auditoria>();
    public DbSet<Ciudad> Ciudades => Set<Ciudad>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<ClienteVehiculo> ClienteVehiculos => Set<ClienteVehiculo>();
    public DbSet<Departamento> Departamentos => Set<Departamento>();
    public DbSet<DetalleOrden> DetalleOrdenes => Set<DetalleOrden>();
    public DbSet<Direccion> Direcciones => Set<Direccion>();
    public DbSet<Documento> Documentos => Set<Documento>();
    public DbSet<EspecificacionesVehiculo> EspecificacionesVehiculos => Set<EspecificacionesVehiculo>();
    public DbSet<Factura> Facturas => Set<Factura>();
    public DbSet<OrdenServicio> OrdenServicios => Set<OrdenServicio>();
    public DbSet<Pais> Paises => Set<Pais>();
    public DbSet<Personal> Personales => Set<Personal>();
    public DbSet<Repuesto> Repuestos => Set<Repuesto>();
    public DbSet<Vehiculo> Vehiculos => Set<Vehiculo>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(new AuditInterceptor());
    }

}
 