using Application.Abstractions;
using Application.Common;
using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Features.OrdenesServicio.Commands;

public class CrearOrdenServicioConLogicaHandler(
    IUnitOfWork unitOfWork) : IRequestHandler<CrearOrdenServicioConLogica, PagedResult<OrdenServicio>>
{
    public async Task<PagedResult<OrdenServicio>> Handle(CrearOrdenServicioConLogica request, CancellationToken cancellationToken)
    {
        // 1. Validar que el vehículo no tenga órdenes activas
        var ordenesActivas = await unitOfWork.OrdenServicios.GetByEstadoAsync(EstadoOrdenServicio.EnProceso);
        var ordenActiva = ordenesActivas.FirstOrDefault(o => o.VehiculoId == request.OrdenServicio.VehiculoId);

        if (ordenActiva != null)
        {
            throw new InvalidOperationException($"El vehículo ya tiene una orden de servicio activa. ID: {ordenActiva.Id}");
        }

        // 2. Validar disponibilidad de repuestos
        var repuestosRequeridos = new List<Repuesto>();
        foreach (var repuestoId in request.RepuestosIds)
        {
            var repuesto = await unitOfWork.Repuestos.GetByIdAsync(repuestoId);
            if (repuesto == null)
            {
                throw new InvalidOperationException($"Repuesto con ID {repuestoId} no encontrado");
            }

            if (repuesto.StockActual <= 0)
            {
                throw new InvalidOperationException($"Repuesto {repuesto.Nombre} fuera de stock");
            }

            repuestosRequeridos.Add(repuesto);
        }

        // 3. Calcular fecha estimada según tipo de servicio
        var fechaEstimada = CalcularFechaEstimada(request.OrdenServicio.TipoOrdenServicio);

        // 4. Obtener el ClienteId del vehículo
        var vehiculo = await unitOfWork.Vehiculos.GetByIdAsync(request.OrdenServicio.VehiculoId);
        if (vehiculo == null)
        {
            throw new InvalidOperationException($"Vehículo {request.OrdenServicio.VehiculoId} no encontrado");
        }

        // 5. Crear la orden de servicio
        var orden = new OrdenServicio
        {
            ClienteId = 1, // Simplificado por ahora, debería obtenerse del vehículo
            VehiculoId = request.OrdenServicio.VehiculoId,
            PersonalId = request.OrdenServicio.PersonalId,
            TipoOrdenServicio = request.OrdenServicio.TipoOrdenServicio,
            Descripcion = request.OrdenServicio.Descripcion,
            FechaCreacion = DateTime.UtcNow,
            FechaEstimadaEntrega = fechaEstimada,
            Estado = EstadoOrdenServicio.Recibida,
            MontoEstimado = request.OrdenServicio.ValorManoObra
        };

        await unitOfWork.OrdenServicios.AddAsync(orden);
        await unitOfWork.CommitAsync();

        // 6. Reservar repuestos (crear detalles de orden)
        foreach (var repuesto in repuestosRequeridos)
        {
            var detalle = new DetalleOrden
            {
                Id_OrdenServicio = orden.Id,
                Id_Repuesto = repuesto.Id,
                Cantidad = 1, // Por defecto 1, se puede personalizar
                Precio = repuesto.Precio
            };

            await unitOfWork.DetalleOrdenes.AddAsync(detalle);

            // Descontar del inventario
            repuesto.StockActual -= 1;
            await unitOfWork.Repuestos.UpdateAsync(repuesto);
        }

        await unitOfWork.CommitAsync();

        return new PagedResult<OrdenServicio>
        {
            Items = new[] { orden },
            TotalCount = 1,
            PageNumber = 1,
            PageSize = 1
        };
    }

    private static DateTime CalcularFechaEstimada(TipoOrdenServicio tipo)
    {
        var diasAdicionales = tipo switch
        {
            TipoOrdenServicio.MantenimientoPreventivo => 1,
            TipoOrdenServicio.Reparacion => 3,
            TipoOrdenServicio.Diagnostico => 1,
            _ => 2
        };

        return DateTime.UtcNow.AddDays(diasAdicionales);
    }
}