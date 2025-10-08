using System;

namespace Domain.Entities;

public class Repuesto
{
    public string? Id { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public int Stock { get; set; }
    public decimal Precio { get; set; }
    public ICollection<DetalleOrden>? DetallesOrdenes { get; set; }
}
