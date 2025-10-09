using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class RepuestoRepository(AppDbContext context) : IRepuestoRepository
{
    public async Task<Repuesto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Repuestos
            .Include(r => r.DetallesOrdenes)
            .FirstOrDefaultAsync(r => r.Id == id, ct);
    }

    public async Task<Repuesto?> GetByCodigoAsync(string codigo, CancellationToken ct = default)
    {
        return await context.Repuestos
            .FirstOrDefaultAsync(r => r.CodigoRepuesto == codigo, ct);
    }

    public async Task<IReadOnlyList<Repuesto>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.Repuestos
            .OrderBy(r => r.Nombre)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Repuesto>> GetPagedAsync(int page, int size, string? q, CancellationToken ct = default)
    {
        var query = context.Repuestos.AsQueryable();

        if (!string.IsNullOrEmpty(q))
        {
            query = query.Where(r => r.Nombre.Contains(q) || 
                                   r.CodigoRepuesto.Contains(q) ||
                                   (r.Descripcion != null && r.Descripcion.Contains(q)) ||
                                   (r.Marca != null && r.Marca.Contains(q)) ||
                                   (r.Categoria != null && r.Categoria.Contains(q)));
        }

        return await query
            .Skip((page - 1) * size)
            .Take(size)
            .OrderBy(r => r.Nombre)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<Repuesto>> GetLowStockAsync(CancellationToken ct = default)
    {
        return await context.Repuestos
            .Where(r => r.StockActual <= r.StockMinimo)
            .OrderBy(r => r.StockActual)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Repuesto>> GetByCategoriaAsync(string categoria, CancellationToken ct = default)
    {
        return await context.Repuestos
            .Where(r => r.Categoria == categoria)
            .OrderBy(r => r.Nombre)
            .ToListAsync(ct);
    }

    public async Task<Repuesto> AddAsync(Repuesto repuesto, CancellationToken ct = default)
    {
        var entry = await context.Repuestos.AddAsync(repuesto, ct);
        await context.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public async Task UpdateAsync(Repuesto repuesto, CancellationToken ct = default)
    {
        context.Repuestos.Update(repuesto);
        await context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(Repuesto repuesto, CancellationToken ct = default)
    {
        context.Repuestos.Remove(repuesto);
        await context.SaveChangesAsync(ct);
    }
}