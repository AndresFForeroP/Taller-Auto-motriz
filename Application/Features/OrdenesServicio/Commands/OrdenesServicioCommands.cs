using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Features.OrdenesServicio.Commands;

public record CreateOrdenServicio(
    int ClienteId,
    int VehiculoId,
    int? PersonalId,
    TipoOrdenServicio TipoOrdenServicio,
    EstadoOrdenServicio Estado,
    string Descripcion,
    DateTime? FechaEstimadaEntrega = null,
    decimal? MontoEstimado = null,
    string? Observaciones = null
) : IRequest<OrdenServicio>;

public record UpdateOrdenServicio(
    int Id,
    int ClienteId,
    int VehiculoId,
    int? PersonalId,
    TipoOrdenServicio TipoOrdenServicio,
    EstadoOrdenServicio Estado,
    string Descripcion,
    DateTime? FechaEstimadaEntrega = null,
    DateTime? FechaEntrega = null,
    decimal? MontoEstimado = null,
    decimal? MontoFinal = null,
    string? Observaciones = null
) : IRequest<bool>;

public record UpdateEstadoOrdenServicio(int Id, EstadoOrdenServicio Estado) : IRequest<bool>;

public record DeleteOrdenServicio(int Id) : IRequest<bool>;