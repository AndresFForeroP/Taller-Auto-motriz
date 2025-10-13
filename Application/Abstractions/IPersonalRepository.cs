using Domain.Entities;
using Domain.Enums;

namespace Application.Abstractions;

public interface IPersonalRepository
{
    Task<Domain.Entities.Personal?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Domain.Entities.Personal?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<IReadOnlyList<Domain.Entities.Personal>> GetAllAsync(CancellationToken ct = default);
    Task<(IEnumerable<Domain.Entities.Personal> Items, int TotalCount)> GetPagedAsync(int page, int size, string? search, CancellationToken ct = default);
    Task<IReadOnlyList<Domain.Entities.Personal>> GetByRolAsync(Rol rol, CancellationToken ct = default);
    Task<bool> ExistsEmailAsync(string email, CancellationToken ct = default);
    Task<Domain.Entities.Personal> AddAsync(Domain.Entities.Personal personal, CancellationToken ct = default);
    Task UpdateAsync(Domain.Entities.Personal personal, CancellationToken ct = default);
    Task RemoveAsync(Domain.Entities.Personal personal, CancellationToken ct = default);
}