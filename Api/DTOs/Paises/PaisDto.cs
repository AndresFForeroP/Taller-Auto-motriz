namespace Api.DTOs.Paises;

public record PaisDto(
    int Id,
    string Nombre,
    int CantidadDepartamentos
);