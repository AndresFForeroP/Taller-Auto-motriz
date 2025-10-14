using Application.Abstractions;
using Application.Common;
using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Features.OrdenesServicio.Queries;

public sealed class GetOrdenServicioByIdHandler(IOrdenServicioRepository repo) : IRequestHandler<GetOrdenServicioById, OrdenServicio?>
{
    public async Task<OrdenServicio?> Handle(GetOrdenServicioById request, CancellationToken cancellationToken)
    {
        return await repo.GetByIdAsync(request.Id, cancellationToken);
    }
}

public sealed class GetOrdenesServicioPagedHandler(IOrdenServicioRepository repo) : IRequestHandler<GetOrdenesServicioPaged, PagedResult<OrdenServicio>>
{
    public async Task<PagedResult<OrdenServicio>> Handle(GetOrdenesServicioPaged request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await repo.GetPagedAsync(request.PageNumber, request.PageSize, request.Estado, request.ClienteId, null, null, cancellationToken);

        return new PagedResult<OrdenServicio>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}

public sealed class GetOrdenesServicioByClienteHandler(IOrdenServicioRepository repo) : IRequestHandler<GetOrdenesServicioByCliente, IEnumerable<OrdenServicio>>
{
    public async Task<IEnumerable<OrdenServicio>> Handle(GetOrdenesServicioByCliente request, CancellationToken cancellationToken)
    {
        return await repo.GetByClienteIdAsync(request.ClienteId, cancellationToken);
    }
}

public sealed class GetOrdenesServicioByVehiculoHandler(IOrdenServicioRepository repo) : IRequestHandler<GetOrdenesServicioByVehiculo, IEnumerable<OrdenServicio>>
{
    public async Task<IEnumerable<OrdenServicio>> Handle(GetOrdenesServicioByVehiculo request, CancellationToken cancellationToken)
    {
        // Para vehículo, usamos el método paged con filtro
        var (items, _) = await repo.GetPagedAsync(1, 1000, null, null, null, null, cancellationToken);
        return items.Where(o => o.VehiculoId == request.VehiculoId);
    }
}

public sealed class GetOrdenesServicioByEstadoHandler(IOrdenServicioRepository repo) : IRequestHandler<GetOrdenesServicioByEstado, IEnumerable<OrdenServicio>>
{
    public async Task<IEnumerable<OrdenServicio>> Handle(GetOrdenesServicioByEstado request, CancellationToken cancellationToken)
    {
        return await repo.GetByEstadoAsync(request.Estado, cancellationToken);
    }
}

public sealed class GetOrdenesServicioByFechaHandler(IOrdenServicioRepository repo) : IRequestHandler<GetOrdenesServicioByFecha, IEnumerable<OrdenServicio>>
{
    public async Task<IEnumerable<OrdenServicio>> Handle(GetOrdenesServicioByFecha request, CancellationToken cancellationToken)
    {
        var (items, _) = await repo.GetPagedAsync(1, 1000, null, null, request.FechaInicio, request.FechaFin, cancellationToken);
        return items;
    }
}