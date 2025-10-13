using Application.Features.Paises.Commands;
using Application.Features.Paises.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaisesController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var pais = await mediator.Send(new GetPaisById(id));
        if (pais == null)
            return NotFound();
        
        return Ok(pais);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var paises = await mediator.Send(new GetPaises());
        return Ok(paises);
    }

    [HttpGet("nombre/{nombre}")]
    public async Task<IActionResult> GetByNombre(string nombre)
    {
        var pais = await mediator.Send(new GetPaisByNombre(nombre));
        if (pais == null)
            return NotFound();
        
        return Ok(pais);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePais command)
    {
        var pais = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = pais.Id }, pais);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePais command)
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
        var result = await mediator.Send(new DeletePais(id));
        if (!result)
            return NotFound();

        return NoContent();
    }
}