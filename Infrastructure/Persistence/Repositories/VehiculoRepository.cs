using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class VehiculoRepository(AppDbContext context) : IVehiculoRepository
{
    public async Task<Vehiculo?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Vehiculos
            .Include(v => v.EspecificacionesVehiculo)
            .Include(v => v.OrdenesServicios)
            .Include(v => v.ClientesVehiculos)
            .FirstOrDefaultAsync(v => v.Id == id, ct);
    }

    public async Task<Vehiculo?> GetByVinAsync(string vin, CancellationToken ct = default)
    {
        return await context.Vehiculos
            .Include(v => v.EspecificacionesVehiculo)
            .FirstOrDefaultAsync(v => v.Vin!.Value == vin, ct);
    }

    public async Task<IReadOnlyList<Vehiculo>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.Vehiculos
            .Include(v => v.EspecificacionesVehiculo)
            .ToListAsync(ct);
    }

    public async Task<(IEnumerable<Vehiculo> Items, int TotalCount)> GetPagedAsync(int page, int size, string? search, CancellationToken ct = default)
    {
        var query = context.Vehiculos.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(v => v.Marca.Contains(search) || 
                                   v.Modelo.Contains(search) ||
                                   v.Color.Contains(search) ||
                                   (v.NumeroPlaca != null && v.NumeroPlaca.Contains(search)));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .Include(v => v.EspecificacionesVehiculo)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<Vehiculo>> GetByClienteIdAsync(int clienteId, CancellationToken ct = default)
    {
        return await context.Vehiculos
            .Where(v => v.ClientesVehiculos!.Any(cv => cv.Id_Cliente == clienteId))
            .Include(v => v.EspecificacionesVehiculo)
            .ToListAsync(ct);
    }

    public async Task<Vehiculo> AddAsync(Vehiculo vehiculo, CancellationToken ct = default)
    {
        var entry = await context.Vehiculos.AddAsync(vehiculo, ct);
        await context.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public async Task UpdateAsync(Vehiculo vehiculo, CancellationToken ct = default)
    {
        context.Vehiculos.Update(vehiculo);
        await context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(Vehiculo vehiculo, CancellationToken ct = default)
    {
        context.Vehiculos.Remove(vehiculo);
        await context.SaveChangesAsync(ct);
    }
}