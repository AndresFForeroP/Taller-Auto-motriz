using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class EspecificacionesVehiculoRepository(AppDbContext context) : IEspecificacionesVehiculoRepository
{
    public async Task<EspecificacionesVehiculo?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.EspecificacionesVehiculos
            .Include(e => e.Vehiculo)
            .FirstOrDefaultAsync(e => e.Id == id, ct);
    }

    public async Task<IReadOnlyList<EspecificacionesVehiculo>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.EspecificacionesVehiculos
            .OrderBy(e => e.Motor)
            .ThenBy(e => e.Transmision)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<EspecificacionesVehiculo>> GetByMotorAsync(string motor, CancellationToken ct = default)
    {
        return await context.EspecificacionesVehiculos
            .Where(e => e.Motor!.Contains(motor))
            .OrderBy(e => e.Transmision)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<EspecificacionesVehiculo>> GetByTransmisionAsync(string transmision, CancellationToken ct = default)
    {
        return await context.EspecificacionesVehiculos
            .Where(e => e.Transmision!.Contains(transmision))
            .OrderBy(e => e.Motor)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<EspecificacionesVehiculo>> GetByVehiculoIdAsync(int vehiculoId, CancellationToken ct = default)
    {
        return await context.EspecificacionesVehiculos
            .Where(e => e.VehiculoId == vehiculoId)
            .OrderBy(e => e.Motor)
            .ThenBy(e => e.Transmision)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<EspecificacionesVehiculo>> GetByCombustibleAsync(string combustible, CancellationToken ct = default)
    {
        return await context.EspecificacionesVehiculos
            .Where(e => e.Combustible == combustible)
            .OrderBy(e => e.Motor)
            .ThenBy(e => e.Transmision)
            .ToListAsync(ct);
    }

    public async Task<EspecificacionesVehiculo?> GetByVehiculoAsync(int vehiculoId, CancellationToken ct = default)
    {
        return await context.EspecificacionesVehiculos
            .FirstOrDefaultAsync(e => e.VehiculoId == vehiculoId, ct);
    }

    public async Task<EspecificacionesVehiculo> AddAsync(EspecificacionesVehiculo especificaciones, CancellationToken ct = default)
    {
        var entry = await context.EspecificacionesVehiculos.AddAsync(especificaciones, ct);
        await context.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public async Task UpdateAsync(EspecificacionesVehiculo especificaciones, CancellationToken ct = default)
    {
        context.EspecificacionesVehiculos.Update(especificaciones);
        await context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(EspecificacionesVehiculo especificaciones, CancellationToken ct = default)
    {
        context.EspecificacionesVehiculos.Remove(especificaciones);
        await context.SaveChangesAsync(ct);
    }
}