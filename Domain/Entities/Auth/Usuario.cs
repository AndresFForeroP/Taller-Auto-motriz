using System;

namespace Domain.Entities.Auth;

public class Usuario : BaseEntity
{
    public int Id { get; set; }
    public string? Nombre { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }

    public int RolId { get; set; }
    public Rol Rol { get; set; } = null!;
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new HashSet<RefreshToken>();
}
