namespace Api.DTOs.DetallesOrden;

public record DetalleOrdenDto(
    int Id,
    int OrdenServicioId,
    int RepuestoId,
    int Cantidad,
    decimal PrecioUnitario,
    decimal SubTotal,
    string NombreRepuesto,
    string CodigoRepuesto
);