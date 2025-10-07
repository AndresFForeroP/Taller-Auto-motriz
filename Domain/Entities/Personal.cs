using System;
using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Personal
{
    public int Id { get; set; }
    public string? Nombre { get; set; }
    public Rol? Rol { get; set; }
    public Email? Correo { get; set; }
    public string? Contrasenia { get; set; }
    public ICollection<Auditoria>? Auditorias { get; set; }
    public ICollection<OrdenServicio>? OrdenesServicios { get; set; }  
}
