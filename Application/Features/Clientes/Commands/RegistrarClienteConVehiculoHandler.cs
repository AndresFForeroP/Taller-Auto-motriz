using Application.Abstractions;
using Application.Common;
using Domain.Entities;
using Domain.ValueObjects;
using MediatR;

namespace Application.Features.Clientes.Commands;

public class RegistrarClienteConVehiculoHandler(
    IUnitOfWork unitOfWork) : IRequestHandler<RegistrarClienteConVehiculo, PagedResult<Cliente>>
{
    public async Task<PagedResult<Cliente>> Handle(RegistrarClienteConVehiculo request, CancellationToken cancellationToken)
    {
        // Crear el cliente
        var cliente = new Cliente
        {
            Nombre = request.Request.Nombre,
            Apellido = request.Request.Apellido,
            Email = new Domain.ValueObjects.Email(request.Request.Email),
            Telefono = request.Request.Telefono,
            FechaRegistro = DateTime.UtcNow
        };

        await unitOfWork.Clientes.AddAsync(cliente);
        await unitOfWork.CommitAsync();

        // Crear los vehículos asociados
        var vehiculos = new List<Vehiculo>();
        foreach (var vehiculoRequest in request.Request.Vehiculos)
        {
            var vehiculo = new Vehiculo
            {
                Marca = vehiculoRequest.Marca,
                Modelo = vehiculoRequest.Modelo,
                Año = vehiculoRequest.Año,
                Vin = Vin.Create(vehiculoRequest.Vin),
                TipoVehiculo = vehiculoRequest.TipoVehiculo,
                Color = vehiculoRequest.Color
            };
            
            vehiculos.Add(vehiculo);
            await unitOfWork.Vehiculos.AddAsync(vehiculo);
        }

        if (vehiculos.Any())
        {
            await unitOfWork.CommitAsync();
        }

        return new PagedResult<Cliente>
        {
            Items = new[] { cliente },
            TotalCount = 1,
            PageNumber = 1,
            PageSize = 1
        };
    }
}