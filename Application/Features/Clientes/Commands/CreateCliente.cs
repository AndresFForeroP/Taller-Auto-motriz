using Domain.Entities;
using MediatR;

namespace Application.Features.Clientes.Commands;

public sealed record CreateCliente(
    string Nombre,
    string Apellido,
    string EmailValue,
    string? Telefono = null,
    string? Password = null
) : IRequest<Cliente>;