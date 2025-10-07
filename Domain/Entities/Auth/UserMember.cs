using System;

namespace Domain.Entities.Auth;

public class UserMember : BaseEntity
{
    public int Id { get; set; }
    public string? Username { get; set; }    // Único
    public string? Email { get; set; }       // Único + Índice
    public string? Password { get; set; }    // Hash BCrypt
    
    // Relaciones
    public ICollection<Rol> Rols { get; set; }
    public ICollection<UserMemberRol> UserMemberRols { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; }

}
