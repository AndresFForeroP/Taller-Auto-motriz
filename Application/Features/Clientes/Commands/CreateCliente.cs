using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Features.Clientes.Commands;

public sealed record CreateCliente(
    string Nombre,
    string Apellido,
    string EmailValue,
    string Contrasenia,
    string? Telefono = null,
    string? NumeroDocumento = null,
    TipoDocumento? TipoDocumento = null
) : IRequest<Cliente>;