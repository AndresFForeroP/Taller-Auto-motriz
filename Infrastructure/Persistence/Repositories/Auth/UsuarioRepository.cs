using System;
using System.Linq.Expressions;
using Application.Abstractions.Auth;
using Domain.Entities.Auth;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Auth;

public class UsuarioRepository(AppDbContext db) : IUsuarioService
{
    public Task<int> CountAsync(string? search = null, CancellationToken ct = default)
    {
        var query = db.Usuarios.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpper();
            query = query.Where(p =>
                p.Nombre!.ToUpper().Contains(term) ||
                p.Email!.ToUpper().Contains(term));
        }
        return query.CountAsync(ct);
    }

    public async Task<Usuario?> GetByNombreAsync(string nombre)
    {
        return await db.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.Nombre!.ToLower() == nombre.ToLower());
    }
    
    public async Task<Usuario?> GetByEmailAsync(string email)
    {
        return await db.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.Email!.ToLower() == email.ToLower());
    }

    public virtual IEnumerable<Usuario> Find(Expression<Func<Usuario, bool>> expression)
    {
        return db.Set<Usuario>().Where(expression);
    }

    public Task<Usuario?> GetByIdAsync(int id, CancellationToken ct = default)
        => db.Usuarios.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<Usuario> GetByRefreshTokenAsync(string refreshToken)
    {
        var user = await db.Usuarios
                .Include(u => u.RefreshTokens)
                .Include(u => u.Rol)
                .SingleOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == refreshToken));

        if (user == null)
            throw new Exception($"Token '{refreshToken}' no encontrado.");

        return user;
    }

    public async Task<IEnumerable<Usuario>> GetAllAsync()
    {
        return await db.Usuarios
                .Include(u => u.Rol)
                .AsNoTracking()
                .ToListAsync();
    }

    public async Task<Usuario> AddAsync(Usuario entity)
    {
        db.Set<Usuario>().Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<Usuario> UpdateAsync(Usuario entity)
    {
        db.Set<Usuario>().Update(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(Usuario entity)
    {
        db.Set<Usuario>().Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<IEnumerable<Usuario>> GetPagedAsync(int pageNumber, int pageSize, string? search = null, CancellationToken ct = default)
    {
        var query = db.Usuarios.Include(u => u.Rol).AsNoTracking();
        
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpper();
            query = query.Where(p =>
                p.Nombre!.ToUpper().Contains(term) ||
                p.Email!.ToUpper().Contains(term));
        }

        return await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }
}
