using Application.Features.Ciudades.Commands;
using Application.Features.Ciudades.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CiudadesController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ciudad = await mediator.Send(new GetCiudadById(id));
        if (ciudad == null)
            return NotFound();
        
        return Ok(ciudad);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var ciudades = await mediator.Send(new GetCiudades());
        return Ok(ciudades);
    }

    [HttpGet("departamento/{departamentoId}")]
    public async Task<IActionResult> GetByDepartamento(int departamentoId)
    {
        var ciudades = await mediator.Send(new GetCiudadesByDepartamento(departamentoId));
        return Ok(ciudades);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCiudad command)
    {
        var ciudad = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = ciudad.Id }, ciudad);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCiudad command)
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
        var result = await mediator.Send(new DeleteCiudad(id));
        if (!result)
            return NotFound();

        return NoContent();
    }
}