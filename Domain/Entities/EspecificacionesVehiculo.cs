using System;
using Domain.ValueObjects;

namespace Domain.Entities;

public class EspecificacionesVehiculo
{
    public int Id { get; set; }
    public int VehiculoId { get; set; }
    public string? Motor { get; set; }
    public string? Transmision { get; set; }
    public string? Combustible { get; set; }
    public decimal? Kilometraje { get; set; }
    public string? Estado { get; set; }
    
    // Navigation properties
    public Vehiculo? Vehiculo { get; set; }
}
