using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Infrastructure.Interceptors;

public class AuditInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        AddAuditEntries(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, 
        InterceptionResult<int> result, 
        CancellationToken cancellationToken = default)
    {
        AddAuditEntries(eventData.Context);
        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void AddAuditEntries(DbContext? context)
    {
        if (context == null) return;

        var auditEntries = new List<Auditoria>();
        var entries = context.ChangeTracker.Entries()
            .Where(e => e.Entity is not Auditoria && 
                       (e.State == EntityState.Added || 
                        e.State == EntityState.Modified || 
                        e.State == EntityState.Deleted))
            .ToList();

        foreach (var entry in entries)
        {
            var auditEntry = new Auditoria
            {
                EntidadAfectada = entry.Entity.GetType().Name,
                MarcaTiempo = DateTime.UtcNow,
                TipoAccion = GetTipoAccion(entry.State),
                Id_Personal = GetCurrentPersonalId(context),
                Detalle = entry.State == EntityState.Modified 
                    ? $"Modificado: {GetOriginalValues(entry)} -> {GetCurrentValues(entry)}"
                    : entry.State == EntityState.Added 
                        ? $"Creado: {GetCurrentValues(entry)}"
                        : $"Eliminado: {GetOriginalValues(entry)}"
            };

            auditEntries.Add(auditEntry);
        }

        if (auditEntries.Any())
        {
            context.Set<Auditoria>().AddRange(auditEntries);
        }
    }

    private static Domain.Enums.TipoAccion GetTipoAccion(EntityState state)
    {
        return state switch
        {
            EntityState.Added => Domain.Enums.TipoAccion.Crear,
            EntityState.Modified => Domain.Enums.TipoAccion.Modificar,
            EntityState.Deleted => Domain.Enums.TipoAccion.Eliminar,
            _ => Domain.Enums.TipoAccion.Crear
        };
    }

    private static int? GetCurrentPersonalId(DbContext context)
    {
        // Aquí puedes obtener el usuario actual del contexto HTTP
        // Por ahora retornamos null para operaciones del sistema
        // Se puede mejorar para obtener el usuario real desde HttpContext
        return null;
    }

    private static string? GetOriginalValues(EntityEntry entry)
    {
        var values = new Dictionary<string, object?>();
        foreach (var property in entry.OriginalValues.Properties)
        {
            values[property.Name] = entry.OriginalValues[property];
        }
        return System.Text.Json.JsonSerializer.Serialize(values);
    }

    private static string? GetCurrentValues(EntityEntry entry)
    {
        var values = new Dictionary<string, object?>();
        foreach (var property in entry.CurrentValues.Properties)
        {
            values[property.Name] = entry.CurrentValues[property];
        }
        return System.Text.Json.JsonSerializer.Serialize(values);
    }
}