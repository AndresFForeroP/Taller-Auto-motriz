using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;
using MediatR;

namespace Application.Features.Vehiculos.Commands;

public sealed record CreateVehiculo(
    string Marca,
    string Modelo,
    int Año,
    string VinValue,
    string Color,
    TipoVehiculo TipoVehiculo,
    decimal? Kilometraje = null,
    string? NumeroPlaca = null,
    string? Motor = null,
    string? Transmision = null,
    string? Combustible = null
) : IRequest<Vehiculo>;