using Application.Abstractions;
using Domain.Entities;
using MediatR;

namespace Application.Features.Vehiculos.Queries;

public sealed class GetVehiculoByVinHandler(IVehiculoRepository repo) : IRequestHandler<GetVehiculoByVin, Vehiculo?>
{
    public async Task<Vehiculo?> Handle(GetVehiculoByVin req, CancellationToken ct)
    {
        return await repo.GetByVinAsync(req.Vin, ct);
    }
}