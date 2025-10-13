using Domain.Entities;

namespace Application.Abstractions;

public interface IEspecificacionesVehiculoRepository
{
    Task<EspecificacionesVehiculo?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<EspecificacionesVehiculo>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<EspecificacionesVehiculo>> GetByMotorAsync(string motor, CancellationToken ct = default);
    Task<IReadOnlyList<EspecificacionesVehiculo>> GetByTransmisionAsync(string transmision, CancellationToken ct = default);
    Task<IReadOnlyList<EspecificacionesVehiculo>> GetByVehiculoIdAsync(int vehiculoId, CancellationToken ct = default);
    Task<IReadOnlyList<EspecificacionesVehiculo>> GetByCombustibleAsync(string combustible, CancellationToken ct = default);
    Task<EspecificacionesVehiculo?> GetByVehiculoAsync(int vehiculoId, CancellationToken ct = default);
    Task<EspecificacionesVehiculo> AddAsync(EspecificacionesVehiculo especificaciones, CancellationToken ct = default);
    Task UpdateAsync(EspecificacionesVehiculo especificaciones, CancellationToken ct = default);
    Task RemoveAsync(EspecificacionesVehiculo especificaciones, CancellationToken ct = default);
}