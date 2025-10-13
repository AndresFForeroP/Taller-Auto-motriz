namespace Api.DTOs.Facturas;

public record FacturaDto(
    int Id,
    int OrdenServicioId,
    string Numero,
    DateTime FechaEmision,
    decimal MontoTotal,
    decimal? Iva,
    string? Observaciones,
    decimal MontoSinIva,
    decimal MontoConIva
);