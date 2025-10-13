using Domain.Entities;
using MediatR;

namespace Application.Features.DetallesOrden.Queries;

public record GetDetalleOrdenById(int Id) : IRequest<DetalleOrden?>;

public record GetDetallesOrden() : IRequest<IEnumerable<DetalleOrden>>;

public record GetDetallesOrdenByOrdenServicio(int OrdenServicioId) : IRequest<IEnumerable<DetalleOrden>>;

public record GetDetallesOrdenByRepuesto(string RepuestoId) : IRequest<IEnumerable<DetalleOrden>>;

public record GetTotalDetallesByOrden(int OrdenId) : IRequest<decimal>;