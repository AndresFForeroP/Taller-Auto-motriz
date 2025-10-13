using Application.Abstractions;
using Domain.Entities;
using Domain.ValueObjects;
using MediatR;

namespace Application.Features.Vehiculos.Commands;

public sealed class CreateVehiculoHandler(IVehiculoRepository repo) : IRequestHandler<CreateVehiculo, Vehiculo>
{
    public async Task<Vehiculo> Handle(CreateVehiculo req, CancellationToken ct)
    {
        // Validar que no exista un vehículo con el mismo VIN
        var vinExistente = await repo.GetByVinAsync(req.VinValue, ct);
        if (vinExistente != null)
            throw new InvalidOperationException("Ya existe un vehículo con este VIN");

        var vin = new Vin(req.VinValue);
        
        var vehiculo = new Vehiculo
        {
            Marca = req.Marca,
            Modelo = req.Modelo,
            Año = req.Año,
            Vin = vin,
            Color = req.Color,
            TipoVehiculo = req.TipoVehiculo,
            NumeroPlaca = req.NumeroPlaca,
            EspecificacionesVehiculo = new EspecificacionesVehiculo
            {
                Motor = req.Motor,
                Transmision = req.Transmision,
                Combustible = req.Combustible,
                Kilometraje = req.Kilometraje
            }
        };

        return await repo.AddAsync(vehiculo, ct);
    }
}