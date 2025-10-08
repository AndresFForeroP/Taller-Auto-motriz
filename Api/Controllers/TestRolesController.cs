using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/test-roles")]
[ApiController]
public class TestRolesController : ControllerBase
{
    /// <summary>
    /// Endpoint público - Sin autenticación
    /// </summary>
    [HttpGet("publico")]
    [AllowAnonymous]
    public IActionResult EndpointPublico()
    {
        return Ok(new
        {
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
        var nombre = User.FindFirst("sub")?.Value;
        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        var rol = User.FindFirst("role")?.Value;

        return Ok(new
        {
            message = "Solo usuarios autenticados pueden ver esto",
            nombre = nombre,
            email = email,
            usuario = email,
            role = rol,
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
        var nombre = User.FindFirst("sub")?.Value;
        var rol = User.FindFirst("role")?.Value;
        return Ok(new
        {
            message = "¡Solo administradores pueden ver esto!",
            usuario = nombre,
            role = rol,
            timestamp = DateTime.UtcNow,
            endpoint = "solo-admin"
        });
    }

    /// <summary>
    /// Solo Mecánicos
    /// </summary>
    [HttpGet("solo-mecanico")]
    [Authorize(Roles = "Mecanico")]
    public IActionResult SoloMecanico()
    {
        var nombre = User.FindFirst("sub")?.Value;
        var rol = User.FindFirst("role")?.Value;
        return Ok(new
        {
            message = "¡Solo mecánicos pueden ver esto!",
            usuario = nombre,
            role = rol,
            timestamp = DateTime.UtcNow,
            endpoint = "solo-mecanico"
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
        var nombre = User.FindFirst("sub")?.Value;
        var rol = User.FindFirst("role")?.Value;
        return Ok(new
        {
            message = "Admin o Mecánico pueden acceder",
            usuario = nombre,
            rol = rol,
            acceso_permitido = new[] { "Admin", "Mecanico" },
            timestamp = DateTime.UtcNow,
            endpoint = "admin-o-mecanico"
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
        var nombre = User.FindFirst("sub")?.Value;
        var rol = User.FindFirst("role")?.Value;
        return Ok(new
        {
            message = "Solo personal del taller puede acceder",
            usuario = nombre,
            rol = rol,
            persona_autorizada = new[] { "Admin", "Mecanico", "Recepcionista" },
            nota = "Los clientes NO pueden ver esto",
            timestamp = DateTime.UtcNow,
            endpoint = "personal-taller"
        });
    }
    
    /// <summary>
    /// Información detallada del usuario actual (para debugging)
    /// </summary>
    [HttpGet("mi-info")]
    [Authorize]
    public IActionResult MiInfo()
    {
        var claims = User.Claims.Select(c => new { 
            Type = c.Type, 
            Value = c.Value 
        }).ToList();

        return Ok(new {
            message = "Información detallada del usuario autenticado",
            nombre = User.FindFirst("sub")?.Value,
            email = User.FindFirst(ClaimTypes.Email)?.Value,
            rol = User.FindFirst("role")?.Value,
            userId = User.FindFirst("uid")?.Value,
            todos_los_claims = claims,
            timestamp = DateTime.UtcNow,
            endpoint = "mi-info"
        });
    }
}