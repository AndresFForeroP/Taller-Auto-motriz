using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class DireccionRepository(AppDbContext context) : IDireccionRepository
{
    public async Task<Direccion?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Direcciones
            .Include(d => d.Ciudad)
                .ThenInclude(c => c!.Departamento)
                .ThenInclude(dep => dep!.Pais)
            .Include(d => d.Cliente)
            .FirstOrDefaultAsync(d => d.Id == id, ct);
    }

    public async Task<IReadOnlyList<Direccion>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.Direcciones
            .Include(d => d.Ciudad)
            .OrderBy(d => d.Description)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Direccion>> GetByClienteIdAsync(int clienteId, CancellationToken ct = default)
    {
        return await context.Direcciones
            .Where(d => d.Cliente!.Id == clienteId)
            .Include(d => d.Ciudad)
            .OrderBy(d => d.Description)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Direccion>> GetByCiudadIdAsync(int ciudadId, CancellationToken ct = default)
    {
        return await context.Direcciones
            .Where(d => d.Id_Ciudad == ciudadId)
            .Include(d => d.Ciudad)
            .OrderBy(d => d.Description)
            .ToListAsync(ct);
    }

    public async Task<Direccion> AddAsync(Direccion direccion, CancellationToken ct = default)
    {
        var entry = await context.Direcciones.AddAsync(direccion, ct);
        await context.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public async Task UpdateAsync(Direccion direccion, CancellationToken ct = default)
    {
        context.Direcciones.Update(direccion);
        await context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(Direccion direccion, CancellationToken ct = default)
    {
        context.Direcciones.Remove(direccion);
        await context.SaveChangesAsync(ct);
    }
}