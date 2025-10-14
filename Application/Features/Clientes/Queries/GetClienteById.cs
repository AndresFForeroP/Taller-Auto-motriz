using Domain.Entities;
using MediatR;

namespace Application.Features.Clientes.Queries;

public sealed record GetClienteById(int Id) : IRequest<Cliente?>;