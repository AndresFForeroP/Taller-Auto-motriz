namespace Api.DTOs.Paises;

public record CreatePaisDto(
    string NombrePais,
    string? Prefijo
);