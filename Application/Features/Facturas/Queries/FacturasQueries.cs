using Domain.Entities;
using MediatR;
using Application.Common;

namespace Application.Features.Facturas.Queries;

public record GetFacturaById(int Id) : IRequest<Factura?>;

public record GetFacturasPaged(int PageNumber, int PageSize, DateTime? FechaDesde = null, DateTime? FechaHasta = null) : IRequest<PagedResult<Factura>>;

public record GetFacturaByNumero(string Numero) : IRequest<Factura?>;

public record GetFacturaByOrdenServicio(int OrdenServicioId) : IRequest<Factura?>;

public record GetFacturasByFechaRango(DateTime FechaInicio, DateTime FechaFin) : IRequest<IEnumerable<Factura>>;