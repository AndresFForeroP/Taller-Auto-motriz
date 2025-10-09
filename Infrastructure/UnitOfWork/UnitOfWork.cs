using System;
using Application.Abstractions;
using Application.Abstractions.Auth;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Persistence.Repositories.Auth;

namespace Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    // Servicios de autenticación
    private IUsuarioService? _usuarioService;
    private IRolService? _rolService;
    
    // Repositorios de negocio
    private IClienteRepository? _clienteRepository;
    private IVehiculoRepository? _vehiculoRepository;
    private IOrdenServicioRepository? _ordenServicioRepository;
    private IRepuestoRepository? _repuestoRepository;
    private IDetalleOrdenRepository? _detalleOrdenRepository;
    private IFacturaRepository? _facturaRepository;
    private IPersonalRepository? _personalRepository;
    private ICiudadRepository? _ciudadRepository;
    private IDepartamentoRepository? _departamentoRepository;
    private IPaisRepository? _paisRepository;
    private IDireccionRepository? _direccionRepository;
    private IDocumentoRepository? _documentoRepository;
    private IAuditoriaRepository? _auditoriaRepository;
    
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
    // Servicios de autenticación
    public IUsuarioService Usuarios => _usuarioService ??= new UsuarioRepository(_context);
    public IRolService Roles => _rolService ??= new RolRepository(_context);
    
    // Repositorios de negocio
    public IClienteRepository Clientes => _clienteRepository ??= new ClienteRepository(_context);
    public IVehiculoRepository Vehiculos => _vehiculoRepository ??= new VehiculoRepository(_context);
    public IOrdenServicioRepository OrdenServicios => _ordenServicioRepository ??= new OrdenServicioRepository(_context);
    public IRepuestoRepository Repuestos => _repuestoRepository ??= new RepuestoRepository(_context);
    public IDetalleOrdenRepository DetalleOrdenes => _detalleOrdenRepository ??= new DetalleOrdenRepository(_context);
    public IFacturaRepository Facturas => _facturaRepository ??= new FacturaRepository(_context);
    public IPersonalRepository Personal => _personalRepository ??= new PersonalRepository(_context);
    public ICiudadRepository Ciudades => _ciudadRepository ??= new CiudadRepository(_context);
    public IDepartamentoRepository Departamentos => _departamentoRepository ??= new DepartamentoRepository(_context);
    public IPaisRepository Paises => _paisRepository ??= new PaisRepository(_context);
    public IDireccionRepository Direcciones => _direccionRepository ??= new DireccionRepository(_context);
    public IDocumentoRepository Documentos => _documentoRepository ??= new DocumentoRepository(_context);
    public IAuditoriaRepository Auditorias => _auditoriaRepository ??= new AuditoriaRepository(_context);
    
    // Métodos de persistencia adicionales
    public Task<int> CommitAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);
}
