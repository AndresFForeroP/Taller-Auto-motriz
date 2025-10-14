using Domain.Entities;

namespace Application.Abstractions;

public interface IPaisRepository
{
    Task<Pais?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Pais?> GetByNombreAsync(string nombre, CancellationToken ct = default);
    Task<IReadOnlyList<Pais>> GetAllAsync(CancellationToken ct = default);
    Task<Pais> AddAsync(Pais pais, CancellationToken ct = default);
    Task UpdateAsync(Pais pais, CancellationToken ct = default);
    Task RemoveAsync(Pais pais, CancellationToken ct = default);
}