using Domain.Enums;

namespace Api.DTOs.Vehiculos;

public record VehiculoDto(
    int Id,
    TipoVehiculo TipoVehiculo,
    string Marca,
    string Modelo,
    int Año,
    string Vin,
    string Color,
    string? NumeroPlaca
);