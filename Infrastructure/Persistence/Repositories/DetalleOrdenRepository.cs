using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class DetalleOrdenRepository(AppDbContext context) : IDetalleOrdenRepository
{
    public async Task<DetalleOrden?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.DetalleOrdenes
            .Include(d => d.OrdenServicio)
            .Include(d => d.Repuesto)
            .FirstOrDefaultAsync(d => d.Id == id, ct);
    }

    public async Task<IReadOnlyList<DetalleOrden>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.DetalleOrdenes
            .Include(d => d.OrdenServicio)
            .Include(d => d.Repuesto)
            .OrderBy(d => d.Id)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<DetalleOrden>> GetByOrdenServicioIdAsync(int ordenId, CancellationToken ct = default)
    {
        return await context.DetalleOrdenes
            .Where(d => d.Id_OrdenServicio == ordenId)
            .Include(d => d.Repuesto)
            .OrderBy(d => d.Id)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<DetalleOrden>> GetByRepuestoIdAsync(string repuestoId, CancellationToken ct = default)
    {
        return await context.DetalleOrdenes
            .Where(d => d.Id_Repuesto == repuestoId)
            .Include(d => d.OrdenServicio)
            .OrderBy(d => d.Id)
            .ToListAsync(ct);
    }

    public async Task<decimal> GetTotalByOrdenServicioIdAsync(int ordenId, CancellationToken ct = default)
    {
        return await context.DetalleOrdenes
            .Where(d => d.Id_OrdenServicio == ordenId)
            .SumAsync(d => d.Cantidad * d.Precio, ct);
    }

    public async Task<DetalleOrden> AddAsync(DetalleOrden detalleOrden, CancellationToken ct = default)
    {
        var entry = await context.DetalleOrdenes.AddAsync(detalleOrden, ct);
        await context.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public async Task UpdateAsync(DetalleOrden detalleOrden, CancellationToken ct = default)
    {
        context.DetalleOrdenes.Update(detalleOrden);
        await context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(DetalleOrden detalleOrden, CancellationToken ct = default)
    {
        context.DetalleOrdenes.Remove(detalleOrden);
        await context.SaveChangesAsync(ct);
    }
}