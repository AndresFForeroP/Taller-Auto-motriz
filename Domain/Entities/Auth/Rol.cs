using System;

namespace Domain.Entities.Auth;

public class Rol : BaseEntity
{
 public int Id { get; set; }
    public string? Name { get; set; }        // Administrator, Manager, Employee
    public string? Description { get; set; }
    
    // Relaciones Many-to-Many
    public ICollection<UserMember> UsersMembers { get; set; }
    public ICollection<UserMemberRol> UserMemberRols { get; set; }
}
