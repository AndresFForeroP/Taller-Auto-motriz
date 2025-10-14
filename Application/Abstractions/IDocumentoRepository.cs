using Domain.Entities;
using Domain.Enums;

namespace Application.Abstractions;

public interface IDocumentoRepository
{
    Task<Documento?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Documento>> GetAllAsync(CancellationToken ct = default);
    Task<Documento?> GetByNumeroDocumentoAsync(string numeroDocumento, CancellationToken ct = default);
    Task<IReadOnlyList<Documento>> GetByTipoDocumentoAsync(TipoDocumento tipoDocumento, CancellationToken ct = default);
    Task<IReadOnlyList<Documento>> GetByClienteIdAsync(int clienteId, CancellationToken ct = default);
    Task<bool> ExistsDocumentoAsync(string numeroDocumento, CancellationToken ct = default);
    Task<Documento> AddAsync(Documento documento, CancellationToken ct = default);
    Task UpdateAsync(Documento documento, CancellationToken ct = default);
    Task RemoveAsync(Documento documento, CancellationToken ct = default);
}