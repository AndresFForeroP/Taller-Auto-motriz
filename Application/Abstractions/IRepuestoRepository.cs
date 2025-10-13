using Domain.Entities;

namespace Application.Abstractions;

public interface IRepuestoRepository
{
    Task<Repuesto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Repuesto?> GetByCodigoAsync(string codigo, CancellationToken ct = default);
    Task<IReadOnlyList<Repuesto>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Repuesto>> GetPagedAsync(int page, int size, string? q, CancellationToken ct = default);
    Task<IEnumerable<Repuesto>> GetLowStockAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Repuesto>> GetByCategoriaAsync(string categoria, CancellationToken ct = default);
    Task<Repuesto> AddAsync(Repuesto repuesto, CancellationToken ct = default);
    Task UpdateAsync(Repuesto repuesto, CancellationToken ct = default);
    Task RemoveAsync(Repuesto repuesto, CancellationToken ct = default);
}