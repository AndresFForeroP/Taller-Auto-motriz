using Domain.Enums;

namespace Api.DTOs.OrdenesServicio;

public record UpdateOrdenServicioDto(
    int ClienteId,
    int VehiculoId,
    int PersonalId,
    TipoOrdenServicio TipoOrdenServicio,
    EstadoOrdenServicio Estado,
    string Descripcion,
    DateTime? FechaEstimadaEntrega = null,
    DateTime? FechaEntrega = null,
    decimal? MontoEstimado = null,
    decimal? MontoFinal = null,
    string? Observaciones = null
);