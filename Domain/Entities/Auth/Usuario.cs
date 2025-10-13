using System;
using Domain.Entities.Auth;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Usuario : BaseEntity
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public Email Email { get; set; } = null!;
    public string? Password { get; set; }
    public string? Telefono { get; set; }
    public decimal? Salario { get; set; }
    public int? Id_Direccion { get; set; }
    public int? Id_Documento { get; set; }
    public int RolId { get; set; }
    public Rol Rol { get; set; } = null!;
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new HashSet<RefreshToken>();
    public Documento? Documento { get; set; }
    public ICollection<OrdenServicio>? OrdenesServicios { get; set; }
    public ICollection<ClienteVehiculo>? ClientesVehiculos { get; set; }
    public Direccion? Direccion { get; set; }

    public ICollection<Auditoria>? Auditorias { get; set; }
}