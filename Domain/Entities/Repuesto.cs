using System;

namespace Domain.Entities;

public class Repuesto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CodigoRepuesto { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int StockMinimo { get; set; }
    public int StockActual { get; set; }
    public string? Marca { get; set; }
    public string? Modelo { get; set; }
    public string? Categoria { get; set; }
    
    // Navigation properties
    public ICollection<DetalleOrden>? DetallesOrdenes { get; set; }
}
