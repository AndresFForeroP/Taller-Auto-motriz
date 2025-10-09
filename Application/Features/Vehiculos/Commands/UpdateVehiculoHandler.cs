using Application.Abstractions;
using Domain.Entities;
using MediatR;

namespace Application.Features.Vehiculos.Commands;

public sealed class UpdateVehiculoHandler(IVehiculoRepository repo) : IRequestHandler<UpdateVehiculo, bool>
{
    public async Task<bool> Handle(UpdateVehiculo req, CancellationToken ct)
    {
        var vehiculo = await repo.GetByIdAsync(req.Id, ct);
        if (vehiculo == null) return false;

        vehiculo.Marca = req.Marca;
        vehiculo.Modelo = req.Modelo;
        vehiculo.Año = req.Año;
        vehiculo.Color = req.Color;
        vehiculo.TipoVehiculo = req.TipoVehiculo;
        vehiculo.NumeroPlaca = req.NumeroPlaca;

        // Actualizar especificaciones si existe
        if (vehiculo.EspecificacionesVehiculo != null)
        {
            vehiculo.EspecificacionesVehiculo.Motor = req.Motor;
            vehiculo.EspecificacionesVehiculo.Transmision = req.Transmision;
            vehiculo.EspecificacionesVehiculo.Combustible = req.Combustible;
            vehiculo.EspecificacionesVehiculo.Kilometraje = req.Kilometraje;
        }
        else if (req.Motor != null || req.Transmision != null || req.Combustible != null || req.Kilometraje != null)
        {
            vehiculo.EspecificacionesVehiculo = new EspecificacionesVehiculo
            {
                Motor = req.Motor,
                Transmision = req.Transmision,
                Combustible = req.Combustible,
                Kilometraje = req.Kilometraje,
                VehiculoId = vehiculo.Id
            };
        }

        await repo.UpdateAsync(vehiculo, ct);
        return true;
    }
}