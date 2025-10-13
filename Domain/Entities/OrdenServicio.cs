using System;
using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Entities;

public class OrdenServicio
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int VehiculoId { get; set; }
    public int? PersonalId { get; set; }
    public TipoOrdenServicio TipoOrdenServicio { get; set; }
    public EstadoOrdenServicio Estado { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaEstimadaEntrega { get; set; }
    public DateTime? FechaEntrega { get; set; }
    public decimal? MontoEstimado { get; set; }
    public decimal? MontoFinal { get; set; }
    public string? Observaciones { get; set; }
    
    // Navigation properties
    public Cliente? Cliente { get; set; }
    public Vehiculo? Vehiculo { get; set; }
    public Personal? Personal { get; set; }
    public ICollection<DetalleOrden>? DetallesOrdenes { get; set; }
    public Factura? Factura { get; set; }
}
