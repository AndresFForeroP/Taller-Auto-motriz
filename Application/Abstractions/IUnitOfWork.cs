using System;
using Application.Abstractions.Auth;

namespace Application.Abstractions;

public interface IUnitOfWork
{
    // Servicios de autenticación
    IUsuarioService Usuarios { get; }
    IRolService Roles { get; }
    
    // Repositorios de negocio
    IClienteRepository Clientes { get; }
    IVehiculoRepository Vehiculos { get; }
    IOrdenServicioRepository OrdenServicios { get; }
    IRepuestoRepository Repuestos { get; }
    IDetalleOrdenRepository DetalleOrdenes { get; }
    IFacturaRepository Facturas { get; }
    IPersonalRepository Personal { get; }
    ICiudadRepository Ciudades { get; }
    IDepartamentoRepository Departamentos { get; }
    IPaisRepository Paises { get; }
    IDireccionRepository Direcciones { get; }
    IDocumentoRepository Documentos { get; }
    IAuditoriaRepository Auditorias { get; }
    
    // Métodos de persistencia
    Task<int> SaveAsync();
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task<int> CommitAsync(CancellationToken ct = default);
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken ct = default);
}
