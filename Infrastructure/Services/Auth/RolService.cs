using System.Linq.Expressions;
using Application.Abstractions.Auth;
using Domain.Entities.Auth;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.Auth;

public class RolService : IRolService
{
    private readonly AppDbContext _context;

    public RolService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Rol?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Rols.FirstOrDefaultAsync(r => r.Id == id, ct);
    }

    public async Task<IEnumerable<Rol>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Rols.ToListAsync(ct);
    }

    public IEnumerable<Rol> Find(Expression<Func<Rol, bool>> expression)
    {
        return _context.Rols.Where(expression);
    }

    public async Task<IEnumerable<Rol>> GetPagedAsync(int pageIndex, int pageSize, string search, CancellationToken ct = default)
    {
        var query = _context.Rols.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(r => r.Name!.Contains(search));
        }

        return await query
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public async Task<int> CountAsync(string? q, CancellationToken ct = default)
    {
        var query = _context.Rols.AsQueryable();

        if (!string.IsNullOrEmpty(q))
        {
            query = query.Where(r => r.Name!.Contains(q));
        }

        return await query.CountAsync(ct);
    }

    public async Task AddAsync(Rol entity, CancellationToken ct = default)
    {
        await _context.Rols.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Rol entity, CancellationToken ct = default)
    {
        _context.Rols.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(Rol entity, CancellationToken ct = default)
    {
        _context.Rols.Remove(entity);
        await _context.SaveChangesAsync(ct);
    }
}