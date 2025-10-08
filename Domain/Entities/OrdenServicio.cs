using System;
using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Entities;

public class OrdenServicio
{
    public int Id { get; set; }
    public int Id_Cliente { get; set; }
    public Vin? Vin { get; set; }
    public TipoOrdenServicio Tipo { get; set; }
    public int? Id_Personal { get; set; }
    public EstadoOrdenServicio EstadoOrdenServicio { get; set; }
    public DateTime FechaIngreso { get; set; }
    public DateTime FechaSalida { get; set; }
    public EspecificacionesVehiculo? EspecificacionesVehiculo { get; set; }
    public Cliente? Cliente { get; set; }
    public ICollection<DetalleOrden>? DetallesOrdenes { get; set; }
    public Factura? Factura { get; set; }
    public Personal? Personal { get; set; }
}
