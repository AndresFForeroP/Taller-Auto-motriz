using Application.Abstractions;
using Domain.Entities;
using MediatR;

namespace Application.Features.Clientes.Queries;

public sealed class GetClientesPagedHandler(IClienteRepository repo) : IRequestHandler<GetClientesPaged, (IEnumerable<Cliente> Items, int TotalCount)>
{
    public async Task<(IEnumerable<Cliente> Items, int TotalCount)> Handle(GetClientesPaged req, CancellationToken ct)
    {
        return await repo.GetPagedAsync(req.Page, req.PageSize, req.Search, ct);
    }
}