using Domain.Entities;
using MediatR;

namespace Application.Features.DetallesOrden.Commands;

public record CreateDetalleOrden(int IdOrdenServicio, string IdRepuesto, int Cantidad, decimal Precio) : IRequest<DetalleOrden>;

public record UpdateDetalleOrden(int Id, int Cantidad, decimal Precio) : IRequest<bool>;

public record DeleteDetalleOrden(int Id) : IRequest<bool>;