using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ClienteVehiculoRepository(AppDbContext context) : IClienteVehiculoRepository
{
    public async Task<ClienteVehiculo?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.ClienteVehiculos
            .Include(cv => cv.Cliente)
            .Include(cv => cv.EspecificacionesVehiculo)
            .FirstOrDefaultAsync(cv => cv.Id == id, ct);
    }

    public async Task<IReadOnlyList<ClienteVehiculo>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.ClienteVehiculos
            .Include(cv => cv.Cliente)
            .Include(cv => cv.EspecificacionesVehiculo)
            .OrderBy(cv => cv.Id)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ClienteVehiculo>> GetByClienteIdAsync(int clienteId, CancellationToken ct = default)
    {
        return await context.ClienteVehiculos
            .Where(cv => cv.Id_Cliente == clienteId)
            .Include(cv => cv.EspecificacionesVehiculo)
            .OrderBy(cv => cv.Id)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ClienteVehiculo>> GetByVehiculoIdAsync(int vehiculoId, CancellationToken ct = default)
    {
        return await context.ClienteVehiculos
            .Where(cv => cv.EspecificacionesVehiculo!.VehiculoId == vehiculoId)
            .Include(cv => cv.Cliente)
            .OrderBy(cv => cv.Id)
            .ToListAsync(ct);
    }

    public async Task<ClienteVehiculo?> GetByClienteVehiculoAsync(int clienteId, int vehiculoId, CancellationToken ct = default)
    {
        return await context.ClienteVehiculos
            .Include(cv => cv.Cliente)
            .Include(cv => cv.EspecificacionesVehiculo)
            .FirstOrDefaultAsync(cv => cv.Id_Cliente == clienteId && cv.EspecificacionesVehiculo!.VehiculoId == vehiculoId, ct);
    }

    public async Task<bool> ExistsRelacionAsync(int clienteId, int vehiculoId, CancellationToken ct = default)
    {
        return await context.ClienteVehiculos
            .AnyAsync(cv => cv.Id_Cliente == clienteId && cv.EspecificacionesVehiculo!.VehiculoId == vehiculoId, ct);
    }

    public async Task<ClienteVehiculo> AddAsync(ClienteVehiculo clienteVehiculo, CancellationToken ct = default)
    {
        var entry = await context.ClienteVehiculos.AddAsync(clienteVehiculo, ct);
        await context.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public async Task UpdateAsync(ClienteVehiculo clienteVehiculo, CancellationToken ct = default)
    {
        context.ClienteVehiculos.Update(clienteVehiculo);
        await context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(ClienteVehiculo clienteVehiculo, CancellationToken ct = default)
    {
        context.ClienteVehiculos.Remove(clienteVehiculo);
        await context.SaveChangesAsync(ct);
    }
}