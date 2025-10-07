using System;

namespace Domain.Entities;

public class Pais
{
    public int Id { get; set; }
    public string? NombrePais { get; set; }
    public string? Prefijo { get; set; }
    public ICollection<Departamento>? Departamentos { get; set; }
}
