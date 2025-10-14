using Domain.Enums;

namespace Api.DTOs.Personal;

public record UpdatePersonalDto(
    string Nombre,
    string Apellido,
    Rol Rol,
    string Email,
    string? Contrasenia = null,
    string? Telefono = null,
    decimal? Salario = null
);