namespace Api.DTOs.Paises;

public record UpdatePaisDto(
    string NombrePais,
    string? Prefijo
);