using System;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string? Nombre { get; set; }
    public Email? Email { get; set; }
    public string? Contrasenia { get; set; }
    public string? Telefono { get; set; }
    public int Id_Direccion { get; set; }
    public int Id_Documento { get; set; }
    public Documento? Documento { get; set; }
    public ICollection<OrdenServicio>? OrdenesServicios { get; set; }
    public ICollection<ClienteVehiculo>? ClientesVehiculos { get; set; }
    public Direccion? Direccion { get; set; }
}
