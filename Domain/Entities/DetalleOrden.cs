using System;

namespace Domain.Entities;

public class DetalleOrden
{
    public int Id { get; set; }
    public int Id_OrdenServicio { get; set; }
    public string? Id_Repuesto { get; set; }
    public int Cantidad { get; set; }
    public decimal Precio { get; set; }
    public ICollection<Repuesto>? Repuestos { get; set; }
    public OrdenServicio? OrdenServicio { get; set; }
}
