namespace Api.DTOs.Facturas;

public record UpdateFacturaDto(
    int OrdenServicioId,
    string Numero,
    DateTime FechaEmision,
    decimal MontoTotal,
    decimal? Iva = null,
    string? Observaciones = null
);