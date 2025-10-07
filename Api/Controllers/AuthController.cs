using System;
using Api.DTOs.Auth;
using Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Registro de nuevos usuarios - Público
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult> RegisterAsync(RegisterDto model)
    {
        var result = await _userService.RegisterAsync(model);
        return Ok(new { message = result });
    }

    /// <summary>
    /// Login - Público
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> LoginAsync(LoginDto model)
    {
        var result = await _userService.GetTokenAsync(model);
        
        if (!result.IsAuthenticated)
        {
            return Unauthorized(new { message = result.Message });
        }

        if (!string.IsNullOrEmpty(result.RefreshToken))
        {
            SetRefreshTokenInCookie(result.RefreshToken);
        }
        
        return Ok(result);
    }

    /// <summary>
    /// Renovar token - Público pero requiere refresh token válido
    /// </summary>
    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshTokenAsync()
    {
        var refreshToken = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(refreshToken))
        {
            return BadRequest(new { message = "Refresh token is missing." });
        }
        
        var response = await _userService.RefreshTokenAsync(refreshToken);
        
        if (!response.IsAuthenticated)
        {
            return Unauthorized(new { message = response.Message });
        }
        
        if (!string.IsNullOrEmpty(response.RefreshToken))
            SetRefreshTokenInCookie(response.RefreshToken);
            
        return Ok(response);
    }

    /// <summary>
    /// Agregar rol - Solo Administradores
    /// </summary>
    [HttpPost("add-role")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddRoleAsync(AddRoleDto model)
    {
        var result = await _userService.AddRoleAsync(model);
        return Ok(new { message = result });
    }

    /// <summary>
    /// Obtener perfil del usuario autenticado
    /// </summary>
    [HttpGet("profile")]
    [Authorize]
    public IActionResult GetProfile()
    {
        var username = User.Identity?.Name;
        var roles = User.Claims
            .Where(c => c.Type == "roles")
            .Select(c => c.Value)
            .ToList();
        var email = User.Claims.FirstOrDefault(c => c.Type == "email")?.Value;

        return Ok(new
        {
            username,
            email,
            roles,
            isAuthenticated = true
        });
    }

    /// <summary>
    /// Endpoint de prueba para Administradores del taller
    /// </summary>
    [HttpGet("admin-only")]
    [Authorize(Policy = "AdminOnly")]
    public IActionResult AdminOnly()
    {
        return Ok(new { message = "¡Solo administradores del taller pueden ver esto!" });
    }

    /// <summary>
    /// Endpoint de prueba para Staff del taller
    /// </summary>
    [HttpGet("staff-taller")]
    [Authorize(Policy = "StaffTaller")]
    public IActionResult StaffTaller()
    {
        var rol = User.FindFirst("roles")?.Value;
        return Ok(new { 
            message = "Acceso autorizado para staff del taller",
            rol,
            timestamp = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Endpoint específico para mecánicos
    /// </summary>
    [HttpGet("mecanico-only")]
    [Authorize(Roles = "Mecanico")]
    public IActionResult MecanicoOnly()
    {
        return Ok(new { message = "Acceso exclusivo para mecánicos" });
    }

    /// <summary>
    /// Endpoint específico para recepcionistas
    /// </summary>
    [HttpGet("recepcionista-only")]
    [Authorize(Roles = "Recepcionista")]
    public IActionResult RecepcionistaOnly()
    {
        return Ok(new { message = "Acceso exclusivo para recepcionistas" });
    }

    private void SetRefreshTokenInCookie(string refreshToken)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Expires = DateTime.UtcNow.AddDays(10),
            Secure = true, // Solo HTTPS en producción
            SameSite = SameSiteMode.Strict
        };
        Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
    }
}