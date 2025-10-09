using Application.Abstractions;
using Domain.Entities;
using MediatR;

namespace Application.Features.OrdenesServicio.Commands;

public sealed class CreateOrdenServicioHandler(IOrdenServicioRepository repo) : IRequestHandler<CreateOrdenServicio, OrdenServicio>
{
    public async Task<OrdenServicio> Handle(CreateOrdenServicio request, CancellationToken cancellationToken)
    {
        var orden = new OrdenServicio
        {
            ClienteId = request.ClienteId,
            VehiculoId = request.VehiculoId,
            PersonalId = request.PersonalId,
            TipoOrdenServicio = request.TipoOrdenServicio,
            Estado = request.Estado,
            Descripcion = request.Descripcion,
            FechaEstimadaEntrega = request.FechaEstimadaEntrega,
            MontoEstimado = request.MontoEstimado,
            Observaciones = request.Observaciones,
            FechaCreacion = DateTime.UtcNow
        };

        return await repo.AddAsync(orden, cancellationToken);
    }
}

public sealed class UpdateOrdenServicioHandler(IOrdenServicioRepository repo) : IRequestHandler<UpdateOrdenServicio, bool>
{
    public async Task<bool> Handle(UpdateOrdenServicio request, CancellationToken cancellationToken)
    {
        var orden = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (orden == null)
            return false;

        orden.ClienteId = request.ClienteId;
        orden.VehiculoId = request.VehiculoId;
        orden.PersonalId = request.PersonalId;
        orden.TipoOrdenServicio = request.TipoOrdenServicio;
        orden.Estado = request.Estado;
        orden.Descripcion = request.Descripcion;
        orden.FechaEstimadaEntrega = request.FechaEstimadaEntrega;
        orden.FechaEntrega = request.FechaEntrega;
        orden.MontoEstimado = request.MontoEstimado;
        orden.MontoFinal = request.MontoFinal;
        orden.Observaciones = request.Observaciones;

        await repo.UpdateAsync(orden, cancellationToken);
        return true;
    }
}

public sealed class DeleteOrdenServicioHandler(IOrdenServicioRepository repo) : IRequestHandler<DeleteOrdenServicio, bool>
{
    public async Task<bool> Handle(DeleteOrdenServicio request, CancellationToken cancellationToken)
    {
        var orden = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (orden == null)
            return false;

        await repo.RemoveAsync(orden, cancellationToken);
        return true;
    }
}