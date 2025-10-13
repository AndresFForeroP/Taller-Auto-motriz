namespace Api.DTOs.DetallesOrden;

public record CreateDetalleOrdenDto(
    int IdOrdenServicio,
    string IdRepuesto,
    int Cantidad,
    decimal Precio
);