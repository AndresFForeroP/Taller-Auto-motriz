using Domain.Entities;

namespace Application.Abstractions;

public interface IVehiculoRepository
{
    Task<Vehiculo?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Vehiculo?> GetByVinAsync(string vin, CancellationToken ct = default);
    Task<IReadOnlyList<Vehiculo>> GetAllAsync(CancellationToken ct = default);
    Task<(IEnumerable<Vehiculo> Items, int TotalCount)> GetPagedAsync(int page, int size, string? search, CancellationToken ct = default);
    Task<IReadOnlyList<Vehiculo>> GetByClienteIdAsync(int clienteId, CancellationToken ct = default);
    Task<Vehiculo> AddAsync(Vehiculo vehiculo, CancellationToken ct = default);
    Task UpdateAsync(Vehiculo vehiculo, CancellationToken ct = default);
    Task RemoveAsync(Vehiculo vehiculo, CancellationToken ct = default);
}