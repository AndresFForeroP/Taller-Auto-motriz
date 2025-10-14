using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/auditorias")]
    [Authorize(Roles = "Admin")] // Solo Admin puede consultar auditorías
    public class AuditoriasController : ControllerBase
    {
        // TODO: Inyectar el servicio/repositorio de auditorías si existe

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // TODO: Reemplazar por la lógica real para obtener auditorías
            // Por ahora, retorna una lista de ejemplo
            var auditorias = new[]
            {
                new { Id = 1, Entidad = "Rol", Accion = "Creación", Fecha = "2025-10-11" },
                new { Id = 2, Entidad = "Cliente", Accion = "Actualización", Fecha = "2025-10-10" }
            };
            return Ok(auditorias);
        }
    }
}
