using System;
using Domain.ValueObjects;

namespace Domain.Entities;

public class ClienteVehiculo
{
    public int Id { get; set; }
    public int Id_Cliente { get; set; }
    public Vin? Vin { get; set; }
    public Cliente? Cliente { get; set; }
    public EspecificacionesVehiculo? EspecificacionesVehiculo { get; set; }
}
