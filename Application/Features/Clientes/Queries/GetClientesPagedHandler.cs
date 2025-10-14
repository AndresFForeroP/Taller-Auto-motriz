using Application.Abstractions;
using Application.Common;
using Domain.Entities;
using MediatR;

namespace Application.Features.Clientes.Queries;

public sealed class GetClientesPagedHandler(IClienteRepository repo) : IRequestHandler<GetClientesPaged, PagedResult<Cliente>>
{
    public async Task<PagedResult<Cliente>> Handle(GetClientesPaged req, CancellationToken ct)
    {
        var result = await repo.GetPagedAsync(req.Page, req.PageSize, req.Search, ct);
        
        return new PagedResult<Cliente>
        {
            Items = result.Items,
            TotalCount = result.TotalCount,
            PageNumber = req.Page,
            PageSize = req.PageSize
        };
    }
}