namespace Api.DTOs.DetallesOrden;

public record UpdateDetalleOrdenDto(
    int Cantidad,
    decimal Precio
);