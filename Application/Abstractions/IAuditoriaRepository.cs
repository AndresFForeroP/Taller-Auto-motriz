using Domain.Entities;
using Domain.Enums;

namespace Application.Abstractions;

public interface IAuditoriaRepository
{
    Task<Auditoria?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Auditoria>> GetAllAsync(CancellationToken ct = default);
    Task<(IEnumerable<Auditoria> Items, int TotalCount)> GetPagedAsync(int page, int size, TipoAccion? tipoAccion = null, string? tablaAfectada = null, DateTime? fechaDesde = null, DateTime? fechaHasta = null, CancellationToken ct = default);
    Task<IReadOnlyList<Auditoria>> GetByTablaAsync(string tabla, CancellationToken ct = default);
    Task<IReadOnlyList<Auditoria>> GetByTipoAccionAsync(TipoAccion tipoAccion, CancellationToken ct = default);
    Task<Auditoria> AddAsync(Auditoria auditoria, CancellationToken ct = default);
}