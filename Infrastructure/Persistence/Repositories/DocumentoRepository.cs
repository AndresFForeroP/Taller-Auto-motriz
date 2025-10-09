using Application.Abstractions;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class DocumentoRepository(AppDbContext context) : IDocumentoRepository
{
    public async Task<Documento?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Documentos
            .Include(d => d.Cliente)
            .FirstOrDefaultAsync(d => d.Id == id, ct);
    }

    public async Task<IReadOnlyList<Documento>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.Documentos
            .Include(d => d.Cliente)
            .OrderBy(d => d.Numero)
            .ToListAsync(ct);
    }

    public async Task<Documento?> GetByNumeroDocumentoAsync(string numeroDocumento, CancellationToken ct = default)
    {
        return await context.Documentos
            .Include(d => d.Cliente)
            .FirstOrDefaultAsync(d => d.Numero == numeroDocumento, ct);
    }

    public async Task<IReadOnlyList<Documento>> GetByTipoDocumentoAsync(TipoDocumento tipoDocumento, CancellationToken ct = default)
    {
        return await context.Documentos
            .Where(d => d.TipoDocumento == tipoDocumento)
            .Include(d => d.Cliente)
            .OrderBy(d => d.Numero)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Documento>> GetByClienteIdAsync(int clienteId, CancellationToken ct = default)
    {
        return await context.Documentos
            .Where(d => d.Cliente!.Id == clienteId)
            .OrderBy(d => d.Numero)
            .ToListAsync(ct);
    }

    public async Task<bool> ExistsDocumentoAsync(string numeroDocumento, CancellationToken ct = default)
    {
        return await context.Documentos
            .AnyAsync(d => d.Numero == numeroDocumento, ct);
    }

    public async Task<Documento> AddAsync(Documento documento, CancellationToken ct = default)
    {
        var entry = await context.Documentos.AddAsync(documento, ct);
        await context.SaveChangesAsync(ct);
        return entry.Entity;
    }

    public async Task UpdateAsync(Documento documento, CancellationToken ct = default)
    {
        context.Documentos.Update(documento);
        await context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(Documento documento, CancellationToken ct = default)
    {
        context.Documentos.Remove(documento);
        await context.SaveChangesAsync(ct);
    }
}