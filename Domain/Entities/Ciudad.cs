using System;

namespace Domain.Entities;

public class Ciudad
{
    public int Id { get; set; }
    public int Id_Departamento { get; set; }
    public string? NombreCiudad { get; set; }
    public ICollection<Direccion>? Direcciones { get; set; }
    public Departamento? Departamento { get; set; }
}
