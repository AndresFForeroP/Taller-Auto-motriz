using MediatR;

namespace Application.Features.Clientes.Commands;

public sealed record UpdateCliente(
    int Id,
    string Nombre,
    string Apellido,
    string EmailValue,
    string? Telefono = null
) : IRequest<bool>;