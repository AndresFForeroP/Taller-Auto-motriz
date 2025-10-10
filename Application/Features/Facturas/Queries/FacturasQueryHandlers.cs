using Domain.Entities;
using Application.Abstractions;
using Application.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Facturas.Queries;

public sealed class GetFacturaByIdHandler(
    IFacturaRepository facturaRepository,
    ILogger<GetFacturaByIdHandler> logger) : IRequestHandler<GetFacturaById, Factura?>
{
    public async Task<Factura?> Handle(GetFacturaById request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Obteniendo factura con ID {FacturaId}", request.Id);
        
        var factura = await facturaRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (factura == null)
        {
            logger.LogWarning("Factura con ID {FacturaId} no encontrada", request.Id);
        }
        
        return factura;
    }
}

public sealed class GetFacturasPagedHandler(
    IFacturaRepository facturaRepository,
    ILogger<GetFacturasPagedHandler> logger) : IRequestHandler<GetFacturasPaged, PagedResult<Factura>>
{
    public async Task<PagedResult<Factura>> Handle(GetFacturasPaged request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Obteniendo facturas paginadas. Página: {PageNumber}, Tamaño: {PageSize}", request.PageNumber, request.PageSize);
        
        var (items, totalCount) = await facturaRepository.GetPagedAsync(
            request.PageNumber, 
            request.PageSize, 
            request.FechaDesde, 
            request.FechaHasta, 
            cancellationToken);
        
        return new PagedResult<Factura>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}

public sealed class GetFacturaByNumeroHandler(
    IFacturaRepository facturaRepository,
    ILogger<GetFacturaByNumeroHandler> logger) : IRequestHandler<GetFacturaByNumero, Factura?>
{
    public async Task<Factura?> Handle(GetFacturaByNumero request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Obteniendo factura con número {Numero}", request.Numero);
        
        var factura = await facturaRepository.GetByNumeroAsync(request.Numero, cancellationToken);
        
        if (factura == null)
        {
            logger.LogWarning("Factura con número {Numero} no encontrada", request.Numero);
        }
        
        return factura;
    }
}

public sealed class GetFacturaByOrdenServicioHandler(
    IFacturaRepository facturaRepository,
    ILogger<GetFacturaByOrdenServicioHandler> logger) : IRequestHandler<GetFacturaByOrdenServicio, Factura?>
{
    public async Task<Factura?> Handle(GetFacturaByOrdenServicio request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Obteniendo factura de la orden de servicio {OrdenServicioId}", request.OrdenServicioId);
        
        var facturas = await facturaRepository.GetByOrdenServicioIdAsync(request.OrdenServicioId, cancellationToken);
        var factura = facturas.FirstOrDefault();
        
        if (factura == null)
        {
            logger.LogWarning("No se encontró factura para la orden de servicio {OrdenServicioId}", request.OrdenServicioId);
        }
        
        return factura;
    }
}

public sealed class GetFacturasByFechaRangoHandler(
    IFacturaRepository facturaRepository,
    ILogger<GetFacturasByFechaRangoHandler> logger) : IRequestHandler<GetFacturasByFechaRango, IEnumerable<Factura>>
{
    public async Task<IEnumerable<Factura>> Handle(GetFacturasByFechaRango request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Obteniendo facturas desde {FechaInicio} hasta {FechaFin}", request.FechaInicio, request.FechaFin);
        
        var (items, _) = await facturaRepository.GetPagedAsync(
            1, 
            int.MaxValue, 
            request.FechaInicio, 
            request.FechaFin, 
            cancellationToken);
        
        return items;
    }
}