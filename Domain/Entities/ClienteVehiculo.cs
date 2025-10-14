using System;

namespace Domain.Entities;

public class ClienteVehiculo
{
    public int Id { get; set; }
    public int Id_Cliente { get; set; }
    public int Id_Vehiculo { get; set; }
    
    // Navigation properties
    public Cliente? Cliente { get; set; }
    public Vehiculo? Vehiculo { get; set; }
}
