using System;

namespace Domain.Entities;

public class Factura
{
    public int Id { get; set; }
    public decimal ManoObra { get; set; }
    public int Id_OrdenServicio { get; set; }
    public decimal MontoTotal { get; set; }
    public DateTime FechaEmision { get; set; }
    public OrdenServicio? OrdenServicio { get; set; }
}
