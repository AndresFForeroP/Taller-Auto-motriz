using Domain.Entities;

namespace Application.Abstractions;

public interface IClienteRepository
{
    Task<Cliente?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Cliente?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<Cliente?> GetByDocumentoAsync(string numeroDocumento, CancellationToken ct = default);
    Task<IReadOnlyList<Cliente>> GetAllAsync(CancellationToken ct = default);
    Task<(IEnumerable<Cliente> Items, int TotalCount)> GetPagedAsync(int page, int size, string? search, CancellationToken ct = default);
    Task<int> CountAsync(string? q, CancellationToken ct = default);
    Task<bool> ExistsEmailAsync(string email, CancellationToken ct = default);
    Task<Cliente> AddAsync(Cliente cliente, CancellationToken ct = default);
    Task UpdateAsync(Cliente cliente, CancellationToken ct = default);
    Task RemoveAsync(Cliente cliente, CancellationToken ct = default);
}