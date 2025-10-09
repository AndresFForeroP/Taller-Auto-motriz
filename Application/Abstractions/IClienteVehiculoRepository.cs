using Domain.Entities;

namespace Application.Abstractions;

public interface IClienteVehiculoRepository
{
    Task<ClienteVehiculo?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<ClienteVehiculo>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ClienteVehiculo>> GetByClienteIdAsync(int clienteId, CancellationToken ct = default);
    Task<IReadOnlyList<ClienteVehiculo>> GetByVehiculoIdAsync(int vehiculoId, CancellationToken ct = default);
    Task<ClienteVehiculo?> GetByClienteVehiculoAsync(int clienteId, int vehiculoId, CancellationToken ct = default);
    Task<bool> ExistsRelacionAsync(int clienteId, int vehiculoId, CancellationToken ct = default);
    Task<ClienteVehiculo> AddAsync(ClienteVehiculo clienteVehiculo, CancellationToken ct = default);
    Task UpdateAsync(ClienteVehiculo clienteVehiculo, CancellationToken ct = default);
    Task RemoveAsync(ClienteVehiculo clienteVehiculo, CancellationToken ct = default);
}