using Domain.Entities;

namespace Application.Abstractions;

public interface IDetalleOrdenRepository
{
    Task<DetalleOrden?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<DetalleOrden>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<DetalleOrden>> GetByOrdenServicioIdAsync(int ordenServicioId, CancellationToken ct = default);
    Task<IReadOnlyList<DetalleOrden>> GetByRepuestoIdAsync(string repuestoId, CancellationToken ct = default);
    Task<decimal> GetTotalByOrdenServicioIdAsync(int ordenId, CancellationToken ct = default);
    Task<DetalleOrden> AddAsync(DetalleOrden detalleOrden, CancellationToken ct = default);
    Task UpdateAsync(DetalleOrden detalleOrden, CancellationToken ct = default);
    Task RemoveAsync(DetalleOrden detalleOrden, CancellationToken ct = default);
}