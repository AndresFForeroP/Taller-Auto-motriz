using MediatR;

namespace Application.Features.Clientes.Commands;

public sealed record DeleteCliente(int Id) : IRequest<bool>;