namespace Api.DTOs.Clientes;

public record ClienteDto(
    int Id,
    string Nombre,
    string Apellido,
    string Email,
    string? Telefono,
    int? IdDireccion,
    int? IdDocumento,
    DateTime FechaRegistro
);