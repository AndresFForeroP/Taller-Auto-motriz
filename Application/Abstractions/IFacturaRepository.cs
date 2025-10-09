using Domain.Entities;

namespace Application.Abstractions;

public interface IFacturaRepository
{
    Task<Factura?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Factura?> GetByNumeroAsync(string numero, CancellationToken ct = default);
    Task<IReadOnlyList<Factura>> GetAllAsync(CancellationToken ct = default);
    Task<(IEnumerable<Factura> Items, int TotalCount)> GetPagedAsync(int page, int size, DateTime? fechaDesde = null, DateTime? fechaHasta = null, CancellationToken ct = default);
    Task<IReadOnlyList<Factura>> GetByOrdenServicioIdAsync(int ordenServicioId, CancellationToken ct = default);
    Task<Factura> AddAsync(Factura factura, CancellationToken ct = default);
    Task UpdateAsync(Factura factura, CancellationToken ct = default);
    Task RemoveAsync(Factura factura, CancellationToken ct = default);
}