using Domain.Enums;

namespace Api.DTOs.Clientes;

public record CreateClienteDto(
    string Nombre, 
    string Apellido, 
    string Email, 
    string? Telefono, 
    int? IdDireccion,
    int? IdDocumento,
    string? NumeroDocumento,
    TipoDocumento? TipoDocumento
);