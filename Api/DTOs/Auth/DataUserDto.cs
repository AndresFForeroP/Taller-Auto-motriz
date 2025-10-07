using System;
using System.Text.Json.Serialization;

namespace Api.DTOs.Auth;

public class DataUserDto
{
    public string? Message { get; set; }
    public bool IsAuthenticated { get; set; }
    public string? Nombre { get; set; }
    public string? Email { get; set; }
    public string? Rol { get; set; }
    public string? Token { get; set; }
    public DateTime? TokenExpires { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime RefreshTokenExpires { get; set; }

}