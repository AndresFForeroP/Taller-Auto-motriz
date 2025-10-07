using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TestRolesController : BaseApiController
{
    /// <summary>
    /// Endpoint público - Sin autenticación
    /// </summary>
    [HttpGet("publico")]
    [AllowAnonymous]
    public IActionResult EndpointPublico()
    {
        return Ok(new { 
            message = "Este endpoint es público, cualquiera puede acceder",
            timestamp = DateTime.UtcNow 
        });
    }

    /// <summary>
    /// Endpoint autenticado - Cualquier usuario logueado
    /// </summary>
    [HttpGet("autenticado")]
    [Authorize]
    public IActionResult EndpointAutenticado()
    {
        var username = User.Identity?.Name;
        var roles = User.Claims
            .Where(c => c.Type == "roles")
            .Select(c => c.Value)
            .ToList();

        return Ok(new { 
            message = "Solo usuarios autenticados pueden ver esto",
            usuario = username,
            roles = roles,
            timestamp = DateTime.UtcNow 
        });
    }

    /// <summary>
    /// Solo Administradores
    /// </summary>
    [HttpGet("solo-admin")]
    [Authorize(Roles = "Admin")]
    public IActionResult SoloAdmin()
    {
        return Ok(new { 
            message = "¡Solo administradores pueden ver esto!",
            usuario = User.Identity?.Name,
            timestamp = DateTime.UtcNow 
        });
    }

    /// <summary>
    /// Solo Mecánicos
    /// </summary>
    [HttpGet("solo-mecanico")]
    [Authorize(Roles = "Mecanico")]
    public IActionResult SoloMecanico()
    {
        return Ok(new { 
            message = "¡Solo mecánicos pueden ver esto!",
            usuario = User.Identity?.Name,
            timestamp = DateTime.UtcNow 
        });
    }

    /// <summary>
    /// Admin O Mecánico (múltiples roles)
    /// </summary>
    [HttpGet("admin-o-mecanico")]
    [Authorize(Roles = "Admin,Mecanico")]
    public IActionResult AdminOMecanico()
    {
        var userRole = User.Claims.FirstOrDefault(c => c.Type == "roles")?.Value;
        
        return Ok(new { 
            message = "Admin o Mecánico pueden acceder",
            usuario = User.Identity?.Name,
            rol = userRole,
            timestamp = DateTime.UtcNow 
        });
    }

    /// <summary>
    /// Personal del taller (todos excepto clientes)
    /// </summary>
    [HttpGet("personal-taller")]
    [Authorize(Roles = "Admin,Mecanico,Recepcionista")]
    public IActionResult PersonalTaller()
    {
        var userRole = User.Claims.FirstOrDefault(c => c.Type == "roles")?.Value;
        
        return Ok(new { 
            message = "Solo personal del taller puede acceder",
            usuario = User.Identity?.Name,
            rol = userRole,
            mensaje_adicional = "Los clientes NO pueden ver esto",
            timestamp = DateTime.UtcNow 
        });
    }
}