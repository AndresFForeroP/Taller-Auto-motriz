using Domain.Enums;

namespace Api.DTOs.OrdenesServicio;

public record OrdenServicioDto(
    int Id,
    int ClienteId,
    int VehiculoId,
    int PersonalId,
    TipoOrdenServicio TipoOrdenServicio,
    EstadoOrdenServicio Estado,
    string Descripcion,
    DateTime FechaCreacion,
    DateTime? FechaEstimadaEntrega,
    DateTime? FechaEntrega,
    decimal? MontoEstimado,
    decimal? MontoFinal,
    string? Observaciones,
    int DiasTranscurridos,
    bool EstaAtrasada,
    decimal MontoCalculado
);