using Domain.Entities;
using Application.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Facturas.Commands;

public sealed class CreateFacturaHandler(
    IFacturaRepository facturaRepository,
    IOrdenServicioRepository ordenServicioRepository,
    ILogger<CreateFacturaHandler> logger) : IRequestHandler<CreateFactura, Factura>
{
    public async Task<Factura> Handle(CreateFactura request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creando factura para orden {OrdenServicioId}", request.OrdenServicioId);

        // Verificar que la orden de servicio existe
        var ordenServicio = await ordenServicioRepository.GetByIdAsync(request.OrdenServicioId);
        if (ordenServicio == null)
        {
            throw new ArgumentException($"No se encontró la orden de servicio con ID {request.OrdenServicioId}");
        }

        var factura = new Factura
        {
            OrdenServicioId = request.OrdenServicioId,
            Numero = request.Numero,
            FechaEmision = request.FechaEmision,
            MontoTotal = request.MontoTotal,
            Iva = request.Iva,
            Observaciones = request.Observaciones,
            OrdenServicio = ordenServicio
        };

        var nuevaFactura = await facturaRepository.AddAsync(factura, cancellationToken);
        logger.LogInformation("Factura creada con ID {FacturaId}", nuevaFactura.Id);

        return nuevaFactura;
    }
}

public sealed class UpdateFacturaHandler(
    IFacturaRepository facturaRepository,
    IOrdenServicioRepository ordenServicioRepository,
    ILogger<UpdateFacturaHandler> logger) : IRequestHandler<UpdateFactura, bool>
{
    public async Task<bool> Handle(UpdateFactura request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Actualizando factura con ID {FacturaId}", request.Id);

        var factura = await facturaRepository.GetByIdAsync(request.Id, cancellationToken);
        if (factura == null)
        {
            logger.LogWarning("Factura con ID {FacturaId} no encontrada", request.Id);
            return false;
        }

        // Verificar que la orden de servicio existe
        var ordenServicio = await ordenServicioRepository.GetByIdAsync(request.OrdenServicioId);
        if (ordenServicio == null)
        {
            throw new ArgumentException($"No se encontró la orden de servicio con ID {request.OrdenServicioId}");
        }

        factura.OrdenServicioId = request.OrdenServicioId;
        factura.Numero = request.Numero;
        factura.FechaEmision = request.FechaEmision;
        factura.MontoTotal = request.MontoTotal;
        factura.Iva = request.Iva;
        factura.Observaciones = request.Observaciones;

        await facturaRepository.UpdateAsync(factura, cancellationToken);
        logger.LogInformation("Factura con ID {FacturaId} actualizada exitosamente", request.Id);

        return true;
    }
}

public sealed class DeleteFacturaHandler(
    IFacturaRepository facturaRepository,
    ILogger<DeleteFacturaHandler> logger) : IRequestHandler<DeleteFactura, bool>
{
    public async Task<bool> Handle(DeleteFactura request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Eliminando factura con ID {FacturaId}", request.Id);

        var factura = await facturaRepository.GetByIdAsync(request.Id, cancellationToken);
        if (factura == null)
        {
            logger.LogWarning("Factura con ID {FacturaId} no encontrada", request.Id);
            return false;
        }

        await facturaRepository.RemoveAsync(factura, cancellationToken);
        logger.LogInformation("Factura con ID {FacturaId} eliminada exitosamente", request.Id);

        return true;
    }
}