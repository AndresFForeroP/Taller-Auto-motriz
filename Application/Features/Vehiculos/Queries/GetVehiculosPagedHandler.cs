using Application.Abstractions;
using Domain.Entities;
using MediatR;

namespace Application.Features.Vehiculos.Queries;

public sealed class GetVehiculosPagedHandler(IVehiculoRepository repo) : IRequestHandler<GetVehiculosPaged, (IEnumerable<Vehiculo> Items, int TotalCount)>
{
    public async Task<(IEnumerable<Vehiculo> Items, int TotalCount)> Handle(GetVehiculosPaged req, CancellationToken ct)
    {
        return await repo.GetPagedAsync(req.Page, req.PageSize, req.Search, ct);
    }
}