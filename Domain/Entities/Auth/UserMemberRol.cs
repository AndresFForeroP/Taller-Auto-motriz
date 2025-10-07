using System;

namespace Domain.Entities.Auth;

public class UserMemberRol : BaseEntity
{
        public int UserMemberId { get; set; }
    public int RolId { get; set; }
    
    // Navegación
    public UserMember UserMembers { get; set; }
    public Rol Rol { get; set; }

}
    