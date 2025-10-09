using Domain.Entities;
using MediatR;

namespace Application.Features.Clientes.Queries;

public record GetClienteByDocumento(string NumeroDocumento) : IRequest<Cliente?>;