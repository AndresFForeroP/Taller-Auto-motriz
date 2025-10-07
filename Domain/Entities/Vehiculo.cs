using System;
using Domain.Enums;

namespace Domain.Entities;

public class Vehiculo
{
    public int Id { get; set; }
    public TipoVehiculo TipoVehiculo { get; set; }
    public string? Marca { get; set; }
    public string? Modelo { get; set; }
    public EspecificacionesVehiculo? especificacionesVehiculo { get; set; }
}
