using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class FacturaRepository(AppDbContext context) : IFacturaRepository
{
    public async Task<Factura?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Facturas
            .Include(f => f.OrdenServicio)
                .ThenInclude(os => os!.Cliente)
            .Include(f => f.OrdenServicio)
                .ThenInclude(os => os!.Vehiculo)
            .FirstOrDefaultAsync(f => f.Id == id, ct);
    }

    public async Task<Factura?> GetByNumeroAsync(string numero, CancellationToken ct = default)
    {
        return await context.Facturas
            .Include(f => f.OrdenServicio)
            .FirstOrDefaultAsync(f => f.Numero == numero, ct);
    }

    public async Task<IReadOnlyList<Factura>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.Facturas
            .Include(f => f.OrdenServicio)
            .OrderByDescending(f => f.FechaEmision)
            .ToListAsync(ct);
    }

    public async Task<(IEnumerable<Factura> Items, int TotalCount)> GetPagedAsync(
        int page, 
        int size, 
        DateTime? fechaDesde = null, 
        DateTime? fechaHasta = null, 
        CancellationToken ct = default)
    {
        var query = context.Facturas
            .Include(f => f.OrdenServicio)
                .ThenInclude(os => os!.Cliente)
            .AsQueryable();

        if (fechaDesde.HasValue)
            query = query.Where(f => f.FechaEmision >= fechaDesde.Value);

        if (fechaHasta.HasValue)
            query = query.Where(f => f.FechaEmision <= fechaHasta.Value);

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(f => f.FechaEmision)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<Factura>> GetByOrdenServicioIdAsync(int ordenServicioId, CancellationToken ct = default)
    {
        return await context.Facturas
            .Where(f => f.OrdenServicioId == ordenServicioId)
            .Include(f => f.OrdenServicio)
            .OrderByDescending(f => f.FechaEmision)
            .ToListAsync(ct);
    }

    public async Task<Factura> AddAsync(Factura factura, CancellationToken ct = default)
    {
        var entry = await context.Facturas.AddAsync(factura, ct);
        await context.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public async Task UpdateAsync(Factura factura, CancellationToken ct = default)
    {
        context.Facturas.Update(factura);
        await context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(Factura factura, CancellationToken ct = default)
    {
        context.Facturas.Remove(factura);
        await context.SaveChangesAsync(ct);
    }
}