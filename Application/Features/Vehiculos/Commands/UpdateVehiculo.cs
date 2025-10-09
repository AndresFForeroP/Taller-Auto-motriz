using Domain.Enums;
using MediatR;

namespace Application.Features.Vehiculos.Commands;

public sealed record UpdateVehiculo(
    int Id,
    string Marca,
    string Modelo,
    int Año,
    string Color,
    TipoVehiculo TipoVehiculo,
    decimal? Kilometraje = null,
    string? NumeroPlaca = null,
    string? Motor = null,
    string? Transmision = null,
    string? Combustible = null
) : IRequest<bool>;