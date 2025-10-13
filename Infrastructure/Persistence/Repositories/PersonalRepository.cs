using Application.Abstractions;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class PersonalRepository(AppDbContext context) : IPersonalRepository
{
    public async Task<Domain.Entities.Personal?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Personales
            .Include(p => p.OrdenesServicios)
            .Include(p => p.Auditorias)
            .FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task<Domain.Entities.Personal?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        return await context.Personales
            .FirstOrDefaultAsync(p => p.Email!.Value == email, ct);
    }

    public async Task<IReadOnlyList<Domain.Entities.Personal>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.Personales
            .OrderBy(p => p.Nombre)
            .ThenBy(p => p.Apellido)
            .ToListAsync(ct);
    }

    public async Task<(IEnumerable<Domain.Entities.Personal> Items, int TotalCount)> GetPagedAsync(int page, int size, string? search, CancellationToken ct = default)
    {
        var query = context.Personales.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(p => p.Nombre.Contains(search) || 
                                   p.Apellido.Contains(search) ||
                                   p.Email!.Value.Contains(search) ||
                                   (p.Telefono != null && p.Telefono.Contains(search)));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .OrderBy(p => p.Nombre)
            .ThenBy(p => p.Apellido)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<Domain.Entities.Personal>> GetByRolAsync(Rol rol, CancellationToken ct = default)
    {
        return await context.Personales
            .Where(p => p.Rol == rol)
            .OrderBy(p => p.Nombre)
            .ThenBy(p => p.Apellido)
            .ToListAsync(ct);
    }

    public async Task<bool> ExistsEmailAsync(string email, CancellationToken ct = default)
    {
        return await context.Personales
            .AnyAsync(p => p.Email!.Value == email, ct);
    }

    public async Task<Domain.Entities.Personal> AddAsync(Domain.Entities.Personal personal, CancellationToken ct = default)
    {
        var entry = await context.Personales.AddAsync(personal, ct);
        await context.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public async Task UpdateAsync(Domain.Entities.Personal personal, CancellationToken ct = default)
    {
        context.Personales.Update(personal);
        await context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(Domain.Entities.Personal personal, CancellationToken ct = default)
    {
        context.Personales.Remove(personal);
        await context.SaveChangesAsync(ct);
    }
}