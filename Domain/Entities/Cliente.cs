using System;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public Email Email { get; set; } = null!;
    public string? Contrasenia { get; set; }
    public string? Telefono { get; set; }
    public int? Id_Direccion { get; set; }
    public int? Id_Documento { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public Documento? Documento { get; set; }
    public ICollection<OrdenServicio>? OrdenesServicios { get; set; }
    public ICollection<ClienteVehiculo>? ClientesVehiculos { get; set; }
    public Direccion? Direccion { get; set; }
}
