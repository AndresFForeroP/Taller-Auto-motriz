namespace Api.DTOs.Facturas;

public record CreateFacturaDto(
    int OrdenServicioId,
    string Numero,
    DateTime FechaEmision,
    decimal MontoTotal,
    decimal? Iva = null,
    string? Observaciones = null
);