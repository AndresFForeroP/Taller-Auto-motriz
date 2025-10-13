using Domain.Enums;

namespace Api.DTOs.Personal;

public record PersonalDto(
    int Id,
    string Nombre,
    string Apellido,
    Rol Rol,
    string Email,
    string? Telefono,
    decimal? Salario,
    DateTime FechaIngreso,
    int TiempoEnEmpresa,
    bool EsActivo
);