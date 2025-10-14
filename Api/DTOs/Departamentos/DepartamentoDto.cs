namespace Api.DTOs.Departamentos;

public record DepartamentoDto(
    int Id,
    int PaisId,
    string Nombre,
    string NombrePais,
    int CantidadCiudades
);