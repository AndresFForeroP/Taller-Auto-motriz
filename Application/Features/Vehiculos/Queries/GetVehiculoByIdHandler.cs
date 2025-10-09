using Application.Abstractions;
using Domain.Entities;
using MediatR;

namespace Application.Features.Vehiculos.Queries;

public sealed class GetVehiculoByIdHandler(IVehiculoRepository repo) : IRequestHandler<GetVehiculoById, Vehiculo?>
{
    public async Task<Vehiculo?> Handle(GetVehiculoById req, CancellationToken ct)
    {
        return await repo.GetByIdAsync(req.Id, ct);
    }
}