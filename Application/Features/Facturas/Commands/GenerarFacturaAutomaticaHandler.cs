using Application.Abstractions;
using Application.Common;
using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Features.Facturas.Commands;

public class GenerarFacturaAutomaticaHandler(
    IUnitOfWork unitOfWork) : IRequestHandler<GenerarFacturaAutomatica, PagedResult<Factura>>
{
    public async Task<PagedResult<Factura>> Handle(GenerarFacturaAutomatica request, CancellationToken cancellationToken)
    {
        // 1. Obtener la orden de servicio
        var orden = await unitOfWork.OrdenServicios.GetByIdAsync(request.OrdenServicioId);
        if (orden == null)
        {
            throw new InvalidOperationException($"Orden de servicio {request.OrdenServicioId} no encontrada");
        }

        // 2. Validar que la orden esté completada
        if (orden.Estado != EstadoOrdenServicio.Completada)
        {
            throw new InvalidOperationException("Solo se pueden facturar órdenes completadas");
        }

        // 3. Verificar si ya existe factura
        var facturaExistente = await unitOfWork.Facturas.GetByOrdenServicioIdAsync(request.OrdenServicioId);
        if (facturaExistente.Any())
        {
            throw new InvalidOperationException("La orden ya tiene una factura generada");
        }

        // 4. Obtener detalles de la orden (repuestos)
        var detalles = await unitOfWork.DetalleOrdenes.GetByOrdenServicioIdAsync(request.OrdenServicioId);
        
        // 5. Calcular totales
        var subtotalRepuestos = detalles.Sum(d => d.Cantidad * d.Precio);
        var manoObra = orden.MontoEstimado ?? 0;
        var subtotal = subtotalRepuestos + manoObra;
        var iva = subtotal * 0.19m; // 19% IVA
        var total = subtotal + iva;

        // 6. Generar número de factura único
        var todasFacturasParaNumero = await unitOfWork.Facturas.GetAllAsync();
        var ultimaFactura = todasFacturasParaNumero.OrderByDescending(f => f.Id).FirstOrDefault();
        var numeroFactura = ultimaFactura != null 
            ? $"FAC-{(ultimaFactura.Id + 1):D6}" 
            : "FAC-000001";

        // 7. Crear la factura usando las propiedades reales
        var factura = new Factura
        {
            Numero = numeroFactura,
            OrdenServicioId = request.OrdenServicioId,
            FechaEmision = DateTime.UtcNow,
            MontoTotal = total,
            Iva = iva,
            Observaciones = $"Factura generada automáticamente - Subtotal: {subtotal}, IVA: {iva}"
        };

        await unitOfWork.Facturas.AddAsync(factura);
        
        // 8. Actualizar estado de la orden
        orden.Estado = EstadoOrdenServicio.Entregada;
        orden.FechaEntrega = DateTime.UtcNow;
        await unitOfWork.OrdenServicios.UpdateAsync(orden);

        await unitOfWork.CommitAsync();

        return new PagedResult<Factura>
        {
            Items = new[] { factura },
            TotalCount = 1,
            PageNumber = 1,
            PageSize = 1
        };
    }
}