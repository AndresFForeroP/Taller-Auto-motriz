namespace Api.DTOs.Clientes;

public record UpdateClienteDto(
    string Nombre,
    string Apellido,
    string Email,
    string? Telefono,
    int? IdDireccion,
    int? IdDocumento
);