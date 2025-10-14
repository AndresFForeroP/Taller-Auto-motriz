using Application.Abstractions;
using MediatR;

namespace Application.Features.Vehiculos.Commands;

public sealed class DeleteVehiculoHandler(IVehiculoRepository repo) : IRequestHandler<DeleteVehiculo, bool>
{
    public async Task<bool> Handle(DeleteVehiculo req, CancellationToken ct)
    {
        var vehiculo = await repo.GetByIdAsync(req.Id, ct);
        if (vehiculo == null) return false;

        // Validar que no tenga órdenes de servicio activas
        if (vehiculo.OrdenesServicios?.Any() == true)
            throw new InvalidOperationException("No se puede eliminar un vehículo con órdenes de servicio");

        await repo.RemoveAsync(vehiculo, ct);
        return true;
    }
}