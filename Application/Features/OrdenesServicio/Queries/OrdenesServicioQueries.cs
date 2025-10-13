using Domain.Entities;
using Domain.Enums;
using MediatR;
using Application.Common;

namespace Application.Features.OrdenesServicio.Queries;

public record GetOrdenServicioById(int Id) : IRequest<OrdenServicio?>;

public record GetOrdenesServicioPaged(int PageNumber, int PageSize, EstadoOrdenServicio? Estado = null, int? ClienteId = null, int? VehiculoId = null) : IRequest<PagedResult<OrdenServicio>>;

public record GetOrdenesServicioByCliente(int ClienteId) : IRequest<IEnumerable<OrdenServicio>>;

public record GetOrdenesServicioByVehiculo(int VehiculoId) : IRequest<IEnumerable<OrdenServicio>>;

public record GetOrdenesServicioByEstado(EstadoOrdenServicio Estado) : IRequest<IEnumerable<OrdenServicio>>;

public record GetOrdenesServicioByFecha(DateTime FechaInicio, DateTime FechaFin) : IRequest<IEnumerable<OrdenServicio>>;