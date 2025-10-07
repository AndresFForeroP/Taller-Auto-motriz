using System;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string? Nombre { get; set; }
    public Email? Email { get; set; }
    public string? Contrasenia { get; set; }
    public string? telefono { get; set; }
    public int Id_direccion { get; set; }
    public int Id_documento { get; set; }
    public Documento Documento { get; set; }
    public ICollection<Ordenservicio> Ordenesservicios { get; set; }
    public ICollection<Clientevehiculo> Clientesvehiculos { get; set; }
    public Direccion Direccion { get; set; }
}
