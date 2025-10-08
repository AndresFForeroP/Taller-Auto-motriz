using System;

namespace Domain.Entities;

public class Departamento
{
    public int Id { get; set; }
    public int Id_Pais { get; set; }
    public string? NombreDepartamento { get; set; }
    public Pais? Pais { get; set; }
    public ICollection<Ciudad>? Ciudades { get; set; }  
}
