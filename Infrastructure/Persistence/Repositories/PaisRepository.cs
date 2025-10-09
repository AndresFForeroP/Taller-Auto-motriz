using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class PaisRepository(AppDbContext context) : IPaisRepository
{
    public async Task<Pais?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Paises
            .Include(p => p.Departamentos)
            .FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task<Pais?> GetByNombreAsync(string nombre, CancellationToken ct = default)
    {
        return await context.Paises
            .FirstOrDefaultAsync(p => p.NombrePais == nombre, ct);
    }

    public async Task<IReadOnlyList<Pais>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.Paises
            .OrderBy(p => p.NombrePais)
            .ToListAsync(ct);
    }

    public async Task<Pais> AddAsync(Pais pais, CancellationToken ct = default)
    {
        var entry = await context.Paises.AddAsync(pais, ct);
        await context.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public async Task UpdateAsync(Pais pais, CancellationToken ct = default)
    {
        context.Paises.Update(pais);
        await context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(Pais pais, CancellationToken ct = default)
    {
        context.Paises.Remove(pais);
        await context.SaveChangesAsync(ct);
    }
}