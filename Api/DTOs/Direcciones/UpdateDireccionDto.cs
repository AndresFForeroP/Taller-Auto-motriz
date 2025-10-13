namespace Api.DTOs.Direcciones;

public record UpdateDireccionDto(
    int IdCiudad,
    string? NumeroDireccion,
    string? Description
);