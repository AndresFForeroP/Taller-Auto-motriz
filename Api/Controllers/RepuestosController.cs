using Application.Features.Repuestos.Commands;
using Application.Features.Repuestos.Queries;
using Api.DTOs.Repuestos;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Todos los endpoints requieren autenticación
public class RepuestosController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var repuesto = await mediator.Send(new GetRepuestoById(id));
        if (repuesto == null)
            return NotFound();
        
        return Ok(repuesto);
    }

    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null, [FromQuery] string? categoria = null)
    {
        var result = await mediator.Send(new GetRepuestosPaged(page, pageSize, search, categoria));
        return Ok(result);
    }

    [HttpGet("codigo/{codigo}")]
    public async Task<IActionResult> GetByCodigo(string codigo)
    {
        var repuesto = await mediator.Send(new GetRepuestoByCodigo(codigo));
        if (repuesto == null)
            return NotFound();
        
        return Ok(repuesto);
    }

    [HttpGet("stock-bajo")]
    public async Task<IActionResult> GetStockBajo()
    {
        var repuestos = await mediator.Send(new GetRepuestosStockBajo());
        return Ok(repuestos);
    }

    [HttpGet("categoria/{categoria}")]
    public async Task<IActionResult> GetByCategoria(string categoria)
    {
        var repuestos = await mediator.Send(new GetRepuestosByCategoria(categoria));
        return Ok(repuestos);
    }

    [HttpPost]
    [EnableRateLimiting("repuestos")]
    [Authorize(Roles = "Admin,Mecanico,Recepcionista")] // Admin, Mecánico y Recepcionista pueden crear repuestos
    public async Task<IActionResult> Create([FromBody] CreateRepuestoDto dto)
    {
        var command = new CreateRepuesto(
            dto.Nombre,
            dto.CodigoRepuesto,
            dto.Descripcion,
            dto.Precio,
            dto.StockMinimo,
            dto.StockActual,
            dto.Marca,
            dto.Modelo,
            dto.Categoria
        );
        var repuesto = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = repuesto.Id }, repuesto);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Recepcionista")] // Admin y Recepcionista pueden actualizar repuestos
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRepuestoDto dto)
    {
        var command = new UpdateRepuesto(
            id,
            dto.Nombre,
            dto.CodigoRepuesto,
            dto.Descripcion,
            dto.Precio,
            dto.StockMinimo,
            dto.StockActual,
            dto.Marca,
            dto.Modelo,
            dto.Categoria
        );
        var result = await mediator.Send(command);
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpPatch("{id}/stock")]
    [Authorize(Roles = "Admin,Recepcionista")] // Admin y Recepcionista pueden actualizar stock (para ventas)
    public async Task<IActionResult> ActualizarStock(int id, [FromBody] int nuevoStock)
    {
        var result = await mediator.Send(new ActualizarStockRepuesto(id, nuevoStock));
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")] // Solo Admin puede eliminar repuestos
    public async Task<IActionResult> Delete(int id)
    {
        var result = await mediator.Send(new DeleteRepuesto(id));
        if (!result)
            return NotFound();

        return NoContent();
    }
}