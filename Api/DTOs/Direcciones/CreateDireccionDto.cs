namespace Api.DTOs.Direcciones;

public record CreateDireccionDto(
    int IdCiudad,
    string? NumeroDireccion,
    string? Description
);