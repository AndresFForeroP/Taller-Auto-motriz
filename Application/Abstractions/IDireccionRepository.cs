using Domain.Entities;

namespace Application.Abstractions;

public interface IDireccionRepository
{
    Task<Direccion?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Direccion>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Direccion>> GetByClienteIdAsync(int clienteId, CancellationToken ct = default);
    Task<IReadOnlyList<Direccion>> GetByCiudadIdAsync(int ciudadId, CancellationToken ct = default);
    Task<Direccion> AddAsync(Direccion direccion, CancellationToken ct = default);
    Task UpdateAsync(Direccion direccion, CancellationToken ct = default);
    Task RemoveAsync(Direccion direccion, CancellationToken ct = default);
}