using Domain.Entities;
using MediatR;

namespace Application.Features.Facturas.Commands;

public record CreateFactura(
    int OrdenServicioId,
    string Numero,
    DateTime FechaEmision,
    decimal MontoTotal,
    decimal? Iva = null,
    string? Observaciones = null
) : IRequest<Factura>;

public record UpdateFactura(
    int Id,
    int OrdenServicioId,
    string Numero,
    DateTime FechaEmision,
    decimal MontoTotal,
    decimal? Iva = null,
    string? Observaciones = null
) : IRequest<bool>;

public record DeleteFactura(int Id) : IRequest<bool>;