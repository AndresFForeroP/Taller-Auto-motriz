using Application.Features.Departamentos.Commands;
using Application.Features.Departamentos.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartamentosController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var departamento = await mediator.Send(new GetDepartamentoById(id));
        if (departamento == null)
            return NotFound();
        
        return Ok(departamento);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var departamentos = await mediator.Send(new GetDepartamentos());
        return Ok(departamentos);
    }

    [HttpGet("pais/{paisId}")]
    public async Task<IActionResult> GetByPais(int paisId)
    {
        var departamentos = await mediator.Send(new GetDepartamentosByPais(paisId));
        return Ok(departamentos);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDepartamento command)
    {
        var departamento = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = departamento.Id }, departamento);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDepartamento command)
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
        var result = await mediator.Send(new DeleteDepartamento(id));
        if (!result)
            return NotFound();

        return NoContent();
    }
}