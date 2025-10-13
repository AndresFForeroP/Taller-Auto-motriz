using Application.Common;
using Domain.Entities;
using MediatR;

namespace Application.Features.Clientes.Commands;

public record ClienteVehiculoRequest(
    string Nombre,
    string Apellido,
    string Email,
    string Telefono,
    List<VehiculoRequest> Vehiculos
);

public record VehiculoRequest(
    string Marca,
    string Modelo,
    int Año,
    string Vin,
    Domain.Enums.TipoVehiculo TipoVehiculo,
    string Color = "No especificado"
);

public record RegistrarClienteConVehiculo(
    ClienteVehiculoRequest Request
) : IRequest<PagedResult<Cliente>>;