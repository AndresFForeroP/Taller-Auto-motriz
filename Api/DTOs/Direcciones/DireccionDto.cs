namespace Api.DTOs.Direcciones;

public record DireccionDto(
    int Id,
    int CiudadId,
    string TipoVia,
    string NombreVia,
    string Numero,
    string Barrio,
    string? CodigoPostal,
    string? Observaciones,
    string DireccionCompleta,
    string NombreCiudad,
    string NombreDepartamento
);