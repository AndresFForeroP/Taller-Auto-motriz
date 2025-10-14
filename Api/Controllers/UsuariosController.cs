using Microsoft.AspNetCore.Mvc;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly AppDbContext _context;
    public UsuariosController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/usuarios
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var usuarios = await _context.Usuarios
            .Include(u => u.Rol)
            .AsNoTracking()
            .Select(u => new Api.DTOs.Usuarios.UsuarioConRolDto
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Email = u.Email,
                RolId = u.RolId,
                RolNombre = u.Rol != null ? u.Rol.Name : null
            })
            .ToListAsync();
        return Ok(usuarios);
    }
}
