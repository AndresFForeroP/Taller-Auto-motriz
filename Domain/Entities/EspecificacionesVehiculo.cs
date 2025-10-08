using System;
using Domain.ValueObjects;

namespace Domain.Entities;

public class EspecificacionesVehiculo
{
    public Vin? Vin { get; set; }
    public string? Matricula { get; set; }
    public int Id_Vehiculo { get; set; }
    public int Año { get; set; }
    public int Kilometraje { get; set; }
    public string? Estado { get; set; }
    public ICollection<ClienteVehiculo>? ClientesVehiculos { get; set; }
    public Vehiculo? Vehiculo { get; set; }
    public ICollection<OrdenServicio>? OrdenesServicios { get; set; }
}
