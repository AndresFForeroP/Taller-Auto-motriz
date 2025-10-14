using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ClienteRepository(AppDbContext context) : IClienteRepository
{
    public async Task<Cliente?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Clientes
            .Include(c => c.OrdenesServicios)
            .Include(c => c.Direccion)
            .Include(c => c.Documento)
            .FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<Cliente?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        return await context.Clientes
            .FirstOrDefaultAsync(c => c.Email!.Value == email, ct);
    }

    public async Task<Cliente?> GetByDocumentoAsync(string numeroDocumento, CancellationToken ct = default)
    {
        return await context.Clientes
            .Include(c => c.Documento)
            .Include(c => c.Direccion)
            .Include(c => c.OrdenesServicios)
            .FirstOrDefaultAsync(c => c.Documento!.Numero == numeroDocumento, ct);
    }

    public async Task<IReadOnlyList<Cliente>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.Clientes
            .Include(c => c.Direccion)
            .ToListAsync(ct);
    }

    public async Task<(IEnumerable<Cliente> Items, int TotalCount)> GetPagedAsync(int page, int size, string? search, CancellationToken ct = default)
    {
        var query = context.Clientes.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(c => c.Nombre.Contains(search) || 
                                   c.Apellido.Contains(search) ||
                                   c.Email!.Value.Contains(search));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .Include(c => c.Direccion)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task<int> CountAsync(string? q, CancellationToken ct = default)
    {
        var query = context.Clientes.AsQueryable();
        if (!string.IsNullOrEmpty(q))
        {
            query = query.Where(c => c.Nombre.Contains(q) || c.Apellido.Contains(q));
        }
        return await query.CountAsync(ct);
    }

    public async Task<bool> ExistsEmailAsync(string email, CancellationToken ct = default)
    {
        return await context.Clientes
            .AnyAsync(c => c.Email!.Value == email, ct);
    }

    public async Task<Cliente> AddAsync(Cliente cliente, CancellationToken ct = default)
    {
        var entry = await context.Clientes.AddAsync(cliente, ct);
        await context.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public async Task UpdateAsync(Cliente cliente, CancellationToken ct = default)
    {
        context.Clientes.Update(cliente);
        await context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(Cliente cliente, CancellationToken ct = default)
    {
        context.Clientes.Remove(cliente);
        await context.SaveChangesAsync(ct);
    }
}