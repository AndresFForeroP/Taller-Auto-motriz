namespace Api.DTOs.Usuarios;

public class UsuarioConRolDto
{
    public int Id { get; set; }
    public string? Nombre { get; set; }
    public string? Email { get; set; }
    public int RolId { get; set; }
    public string? RolNombre { get; set; }
}
