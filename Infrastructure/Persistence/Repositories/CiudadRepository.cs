using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class CiudadRepository(AppDbContext context) : ICiudadRepository
{
    public async Task<Ciudad?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Ciudades
            .Include(c => c.Departamento)
                .ThenInclude(d => d!.Pais)
            .Include(c => c.Direcciones)
            .FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<Ciudad?> GetByNombreAsync(string nombre, CancellationToken ct = default)
    {
        return await context.Ciudades
            .Include(c => c.Departamento)
            .FirstOrDefaultAsync(c => c.NombreCiudad == nombre, ct);
    }

    public async Task<IReadOnlyList<Ciudad>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.Ciudades
            .Include(c => c.Departamento)
            .OrderBy(c => c.NombreCiudad)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Ciudad>> GetByDepartamentoIdAsync(int departamentoId, CancellationToken ct = default)
    {
        return await context.Ciudades
            .Where(c => c.Id_Departamento == departamentoId)
            .OrderBy(c => c.NombreCiudad)
            .ToListAsync(ct);
    }

    public async Task<Ciudad> AddAsync(Ciudad ciudad, CancellationToken ct = default)
    {
        var entry = await context.Ciudades.AddAsync(ciudad, ct);
        await context.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public async Task UpdateAsync(Ciudad ciudad, CancellationToken ct = default)
    {
        context.Ciudades.Update(ciudad);
        await context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(Ciudad ciudad, CancellationToken ct = default)
    {
        context.Ciudades.Remove(ciudad);
        await context.SaveChangesAsync(ct);
    }
}