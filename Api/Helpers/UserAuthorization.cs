using System;

namespace Api.Helpers;

public class UserAuthorization
{
    public enum Roles
    {
        Admin,
        Mecanico,
        recepcionista,
        usuario
        
    }

    public const Roles rol_default = Roles.usuario;

}
