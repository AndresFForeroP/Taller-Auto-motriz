using System;
using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Vehiculo
{
    public int Id { get; set; }
    public TipoVehiculo TipoVehiculo { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Año { get; set; }
    public Vin Vin { get; set; } = null!;
    public string Color { get; set; } = string.Empty;
    public string? NumeroPlaca { get; set; }
    
    // Navigation properties
    public EspecificacionesVehiculo? EspecificacionesVehiculo { get; set; }
    public ICollection<OrdenServicio>? OrdenesServicios { get; set; }
    public ICollection<ClienteVehiculo>? ClientesVehiculos { get; set; }
}
