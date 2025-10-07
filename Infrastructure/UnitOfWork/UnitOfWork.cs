using System;
using Application.Abstractions;
using Application.Abstractions.Auth;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories.Auth;

namespace Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
        private readonly AppDbContext _context;

    private IUsuarioService? _usuarioService;
    private IRolService? _rolService;
    
    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }
    
    public Task<int> SaveAsync() => _context.SaveChangesAsync();
    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);
    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken ct = default)
    {
        await using var tx = await _context.Database.BeginTransactionAsync(ct);
        try
        {
            await operation(ct);
            await _context.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }
    // public IProductRepository Products
    // {
    //     get
    //     {
    //         if (_productRepository == null)
    //         {
    //             _productRepository = new ProductRepository(_context);
    //         }
    //         return _productRepository;
    //     }
    // }
    public IUsuarioService Usuarios => _usuarioService ??= new UsuarioRepository(_context);
    public IRolService Roles => _rolService ??= new RolRepository(_context);

}
