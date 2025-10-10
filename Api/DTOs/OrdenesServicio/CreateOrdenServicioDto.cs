using Domain.Enums;

namespace Api.DTOs.OrdenesServicio;

public record CreateOrdenServicioDto(
    int ClienteId,
    int VehiculoId,
    int? PersonalId,
    TipoOrdenServicio TipoOrdenServicio,
    EstadoOrdenServicio Estado,
    string Descripcion,
    DateTime? FechaEstimadaEntrega = null,
    decimal? MontoEstimado = null,
    string? Observaciones = null
);