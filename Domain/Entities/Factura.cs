using System;

namespace Domain.Entities;

public class Factura
{
    public int Id { get; set; }
    public int OrdenServicioId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public DateTime FechaEmision { get; set; } = DateTime.UtcNow;
    public decimal MontoTotal { get; set; }
    public decimal? Iva { get; set; }
    public string? Observaciones { get; set; }
    
    // Navigation properties
    public OrdenServicio? OrdenServicio { get; set; }
}
