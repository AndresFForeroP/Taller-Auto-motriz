using System;

namespace Domain.Entities.Auth;

public class Usuario : BaseEntity
{
    public int Id { get; set; }
    public string? Nombre { get; set; }      // Nombre completo del usuario
    public string? Email { get; set; }       // Único + Índice (credencial de login)
    public string? Password { get; set; }    // Hash BCrypt
    
    // Relación simplificada: Un usuario tiene un rol
    public int RolId { get; set; }
    public Rol Rol { get; set; } = null!;
    
    // Tokens de renovación
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

}
