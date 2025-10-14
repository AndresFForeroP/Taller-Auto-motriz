using Application.Abstractions;
using Domain.Entities;
using MediatR;

namespace Application.Features.Clientes.Queries;

public sealed class GetClienteByIdHandler(IClienteRepository repo) : IRequestHandler<GetClienteById, Cliente?>
{
    public async Task<Cliente?> Handle(GetClienteById req, CancellationToken ct)
    {
        return await repo.GetByIdAsync(req.Id, ct);
    }
}