namespace Api.DTOs.Ciudades;

public record CiudadDto(
    int Id,
    int DepartamentoId,
    string Nombre,
    string NombreDepartamento,
    string NombrePais
);