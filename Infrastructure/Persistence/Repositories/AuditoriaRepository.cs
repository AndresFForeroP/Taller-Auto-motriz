using Application.Abstractions;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class AuditoriaRepository(AppDbContext context) : IAuditoriaRepository
{
    public async Task<Auditoria?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Auditorias
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<IReadOnlyList<Auditoria>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.Auditorias
            .OrderByDescending(a => a.MarcaTiempo)
            .ToListAsync(ct);
    }

    public async Task<(IEnumerable<Auditoria> Items, int TotalCount)> GetPagedAsync(int page, int size, TipoAccion? tipoAccion = null, string? tablaAfectada = null, DateTime? fechaDesde = null, DateTime? fechaHasta = null, CancellationToken ct = default)
    {
        var query = context.Auditorias.AsQueryable();

        if (tipoAccion.HasValue)
            query = query.Where(a => a.TipoAccion == tipoAccion.Value);

        if (!string.IsNullOrEmpty(tablaAfectada))
            query = query.Where(a => a.EntidadAfectada == tablaAfectada);

        if (fechaDesde.HasValue)
            query = query.Where(a => a.MarcaTiempo >= fechaDesde.Value);

        if (fechaHasta.HasValue)
            query = query.Where(a => a.MarcaTiempo <= fechaHasta.Value);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(a => a.MarcaTiempo)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<Auditoria>> GetByTablaAsync(string tabla, CancellationToken ct = default)
    {
        return await context.Auditorias
            .Where(a => a.EntidadAfectada == tabla)
            .OrderByDescending(a => a.MarcaTiempo)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Auditoria>> GetByTipoAccionAsync(TipoAccion tipoAccion, CancellationToken ct = default)
    {
        return await context.Auditorias
            .Where(a => a.TipoAccion == tipoAccion)
            .OrderByDescending(a => a.MarcaTiempo)
            .ToListAsync(ct);
    }

    public async Task<Auditoria> AddAsync(Auditoria auditoria, CancellationToken ct = default)
    {
        var entry = await context.Auditorias.AddAsync(auditoria, ct);
        await context.SaveChangesAsync(ct);
        return entry.Entity;
    }
}