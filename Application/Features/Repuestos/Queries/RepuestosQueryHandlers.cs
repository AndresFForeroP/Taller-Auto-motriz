using Application.Abstractions;
using Application.Common;
using Domain.Entities;
using MediatR;

namespace Application.Features.Repuestos.Queries;

public sealed class GetRepuestoByIdHandler(IRepuestoRepository repo) : IRequestHandler<GetRepuestoById, Repuesto?>
{
    public async Task<Repuesto?> Handle(GetRepuestoById request, CancellationToken cancellationToken)
    {
        return await repo.GetByIdAsync(request.Id, cancellationToken);
    }
}

public sealed class GetRepuestosPagedHandler(IRepuestoRepository repo) : IRequestHandler<GetRepuestosPaged, PagedResult<Repuesto>>
{
    public async Task<PagedResult<Repuesto>> Handle(GetRepuestosPaged request, CancellationToken cancellationToken)
    {
        var repuestos = await repo.GetPagedAsync(request.PageNumber, request.PageSize, request.Search, cancellationToken);
        
        // Calcular total de elementos (necesario para PagedResult)
        var totalCount = request.Search != null 
            ? repuestos.Count 
            : (await repo.GetAllAsync(cancellationToken)).Count;

        return new PagedResult<Repuesto>
        {
            Items = repuestos,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}

public sealed class GetRepuestoByCodigoHandler(IRepuestoRepository repo) : IRequestHandler<GetRepuestoByCodigo, Repuesto?>
{
    public async Task<Repuesto?> Handle(GetRepuestoByCodigo request, CancellationToken cancellationToken)
    {
        return await repo.GetByCodigoAsync(request.CodigoRepuesto, cancellationToken);
    }
}

public sealed class GetRepuestosStockBajoHandler(IRepuestoRepository repo) : IRequestHandler<GetRepuestosStockBajo, IEnumerable<Repuesto>>
{
    public async Task<IEnumerable<Repuesto>> Handle(GetRepuestosStockBajo request, CancellationToken cancellationToken)
    {
        return await repo.GetLowStockAsync(cancellationToken);
    }
}

public sealed class GetRepuestosByCategoriaHandler(IRepuestoRepository repo) : IRequestHandler<GetRepuestosByCategoria, IEnumerable<Repuesto>>
{
    public async Task<IEnumerable<Repuesto>> Handle(GetRepuestosByCategoria request, CancellationToken cancellationToken)
    {
        return await repo.GetByCategoriaAsync(request.Categoria, cancellationToken);
    }
}