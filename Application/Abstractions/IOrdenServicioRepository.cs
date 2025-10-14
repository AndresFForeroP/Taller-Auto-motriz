using Domain.Entities;
using Domain.Enums;

namespace Application.Abstractions;

public interface IOrdenServicioRepository
{
    Task<OrdenServicio?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<OrdenServicio>> GetAllAsync(CancellationToken ct = default);
    Task<(IEnumerable<OrdenServicio> Items, int TotalCount)> GetPagedAsync(int page, int size, EstadoOrdenServicio? estado = null, int? clienteId = null, DateTime? fechaDesde = null, DateTime? fechaHasta = null, CancellationToken ct = default);
    Task<IReadOnlyList<OrdenServicio>> GetByClienteIdAsync(int clienteId, CancellationToken ct = default);
    Task<IReadOnlyList<OrdenServicio>> GetByEstadoAsync(EstadoOrdenServicio estado, CancellationToken ct = default);
    Task<int> CountAsync(string? q, CancellationToken ct = default);
    Task<OrdenServicio> AddAsync(OrdenServicio orden, CancellationToken ct = default);
    Task UpdateAsync(OrdenServicio orden, CancellationToken ct = default);
    Task RemoveAsync(OrdenServicio orden, CancellationToken ct = default);
}