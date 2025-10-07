using System;

namespace Domain.Entities.Auth;

public class RefreshToken : BaseEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string? Token { get; set; }       // Base64 generado
    public DateTime Expires { get; set; }   // 10 días
    public DateTime Created { get; set; }
    public DateTime? Revoked { get; set; }  // Para invalidar
    
    public bool IsExpired => DateTime.UtcNow >= Expires;
    public bool IsActive => Revoked == null && !IsExpired;
    
    public UserMember UserMember { get; set; }

}
