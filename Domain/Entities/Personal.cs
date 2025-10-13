using System;
using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Personal
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public Rol Rol { get; set; }
    public Email Email { get; set; } = null!;
    public string? Contrasenia { get; set; }
    public string? Telefono { get; set; }
    public decimal? Salario { get; set; }
    public DateTime FechaIngreso { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public ICollection<Auditoria>? Auditorias { get; set; }
    public ICollection<OrdenServicio>? OrdenesServicios { get; set; }  
}
