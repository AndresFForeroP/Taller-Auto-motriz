using System;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Direccion
{
    public int Id { get; set; }
    public int Id_Ciudad { get; set; }
    public NumeroDireccion? NumeroDireccion { get; set; }
    public string? Description { get; set; }
    public Ciudad? Ciudad { get; set; }
    public Cliente? Cliente { get; set; } 
}
