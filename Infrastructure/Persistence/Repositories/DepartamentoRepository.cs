using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class DepartamentoRepository(AppDbContext context) : IDepartamentoRepository
{
    public async Task<Departamento?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Departamentos
            .Include(d => d.Pais)
            .Include(d => d.Ciudades)
            .FirstOrDefaultAsync(d => d.Id == id, ct);
    }

    public async Task<Departamento?> GetByNombreAsync(string nombre, CancellationToken ct = default)
    {
        return await context.Departamentos
            .Include(d => d.Pais)
            .FirstOrDefaultAsync(d => d.NombreDepartamento == nombre, ct);
    }

    public async Task<IReadOnlyList<Departamento>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.Departamentos
            .Include(d => d.Pais)
            .OrderBy(d => d.NombreDepartamento)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Departamento>> GetByPaisIdAsync(int paisId, CancellationToken ct = default)
    {
        return await context.Departamentos
            .Where(d => d.Id_Pais == paisId)
            .OrderBy(d => d.NombreDepartamento)
            .ToListAsync(ct);
    }

    public async Task<Departamento> AddAsync(Departamento departamento, CancellationToken ct = default)
    {
        var entry = await context.Departamentos.AddAsync(departamento, ct);
        await context.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public async Task UpdateAsync(Departamento departamento, CancellationToken ct = default)
    {
        context.Departamentos.Update(departamento);
        await context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(Departamento departamento, CancellationToken ct = default)
    {
        context.Departamentos.Remove(departamento);
        await context.SaveChangesAsync(ct);
    }
}