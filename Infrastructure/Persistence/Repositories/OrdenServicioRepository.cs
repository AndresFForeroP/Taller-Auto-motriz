using Application.Abstractions;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class OrdenServicioRepository(AppDbContext context) : IOrdenServicioRepository
{
    public async Task<OrdenServicio?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.OrdenServicios
            .Include(os => os.Cliente)
            .Include(os => os.Vehiculo)
            .Include(os => os.Personal)
            .Include(os => os.DetallesOrdenes)
            .Include(os => os.Factura)
            .FirstOrDefaultAsync(os => os.Id == id, ct);
    }

    public async Task<IReadOnlyList<OrdenServicio>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.OrdenServicios
            .Include(os => os.Cliente)
            .Include(os => os.Vehiculo)
            .Include(os => os.Personal)
            .ToListAsync(ct);
    }

    public async Task<(IEnumerable<OrdenServicio> Items, int TotalCount)> GetPagedAsync(
        int page, 
        int size, 
        EstadoOrdenServicio? estado = null, 
        int? clienteId = null, 
        DateTime? fechaDesde = null, 
        DateTime? fechaHasta = null, 
        CancellationToken ct = default)
    {
        var query = context.OrdenServicios
            .Include(os => os.Cliente)
            .Include(os => os.Vehiculo)
            .Include(os => os.Personal)
            .AsQueryable();

        if (estado.HasValue)
            query = query.Where(os => os.Estado == estado.Value);

        if (clienteId.HasValue)
            query = query.Where(os => os.ClienteId == clienteId.Value);

        if (fechaDesde.HasValue)
            query = query.Where(os => os.FechaCreacion >= fechaDesde.Value);

        if (fechaHasta.HasValue)
            query = query.Where(os => os.FechaCreacion <= fechaHasta.Value);

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(os => os.FechaCreacion)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<OrdenServicio>> GetByClienteIdAsync(int clienteId, CancellationToken ct = default)
    {
        return await context.OrdenServicios
            .Where(os => os.ClienteId == clienteId)
            .Include(os => os.Vehiculo)
            .Include(os => os.Personal)
            .OrderByDescending(os => os.FechaCreacion)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<OrdenServicio>> GetByEstadoAsync(EstadoOrdenServicio estado, CancellationToken ct = default)
    {
        return await context.OrdenServicios
            .Where(os => os.Estado == estado)
            .Include(os => os.Cliente)
            .Include(os => os.Vehiculo)
            .Include(os => os.Personal)
            .OrderByDescending(os => os.FechaCreacion)
            .ToListAsync(ct);
    }

    public async Task<int> CountAsync(string? q, CancellationToken ct = default)
    {
        var query = context.OrdenServicios.AsQueryable();
        if (!string.IsNullOrEmpty(q))
        {
            query = query.Where(os => os.Descripcion.Contains(q) || 
                                    os.Observaciones!.Contains(q));
        }
        return await query.CountAsync(ct);
    }

    public async Task<OrdenServicio> AddAsync(OrdenServicio orden, CancellationToken ct = default)
    {
        var entry = await context.OrdenServicios.AddAsync(orden, ct);
        await context.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public async Task UpdateAsync(OrdenServicio orden, CancellationToken ct = default)
    {
        context.OrdenServicios.Update(orden);
        await context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(OrdenServicio orden, CancellationToken ct = default)
    {
        context.OrdenServicios.Remove(orden);
        await context.SaveChangesAsync(ct);
    }
}