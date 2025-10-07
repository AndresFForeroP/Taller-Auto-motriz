using System;

namespace Domain.Entities.Auth;

public class Rol : BaseEntity
{
    public int Id { get; set; }
    public string? Name { get; set; }       
    public string? Description { get; set; }
    

    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
