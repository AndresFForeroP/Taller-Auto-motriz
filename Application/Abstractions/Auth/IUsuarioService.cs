using System;
using System.Linq.Expressions;
using Domain.Entities.Auth;

namespace Application.Abstractions.Auth;

public interface IUsuarioService
{
    Task<Usuario?> GetByIdAsync(int id, CancellationToken ct = default);
    IEnumerable<Usuario> Find(Expression<Func<Usuario, bool>> expression);
    Task<IEnumerable<Usuario>> GetAllAsync();
    Task<IEnumerable<Usuario>> GetPagedAsync(int pageNumber, int pageSize, string? search = null, CancellationToken ct = default);
    Task<int> CountAsync(string? search = null, CancellationToken ct = default);
    Task<Usuario> AddAsync(Usuario entity);
    Task<Usuario> UpdateAsync(Usuario entity);
    Task DeleteAsync(Usuario entity);
    Task<Usuario?> GetByNombreAsync(string nombre);
    Task<Usuario?> GetByEmailAsync(string email);
    Task<Usuario> GetByRefreshTokenAsync(string refreshToken);
}
