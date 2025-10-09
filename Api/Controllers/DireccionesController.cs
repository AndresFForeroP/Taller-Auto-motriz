using Application.Features.Direcciones.Commands;
using Application.Features.Direcciones.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DireccionesController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var direccion = await mediator.Send(new GetDireccionById(id));
        if (direccion == null)
            return NotFound();
        
        return Ok(direccion);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var direcciones = await mediator.Send(new GetDirecciones());
        return Ok(direcciones);
    }

    [HttpGet("ciudad/{ciudadId}")]
    public async Task<IActionResult> GetByCiudad(int ciudadId)
    {
        var direcciones = await mediator.Send(new GetDireccionesByCiudad(ciudadId));
        return Ok(direcciones);
    }

    [HttpGet("cliente/{clienteId}")]
    public async Task<IActionResult> GetByCliente(int clienteId)
    {
        var direcciones = await mediator.Send(new GetDireccionesByCliente(clienteId));
        return Ok(direcciones);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDireccion command)
    {
        var direccion = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = direccion.Id }, direccion);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDireccion command)
    {
        if (id != command.Id)
            return BadRequest();

        var result = await mediator.Send(command);
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await mediator.Send(new DeleteDireccion(id));
        if (!result)
            return NotFound();

        return NoContent();
    }
}