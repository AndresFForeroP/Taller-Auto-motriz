using Application.Features.Clientes.Commands;
using Application.Features.Clientes.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Api.Extensions;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var cliente = await mediator.Send(new GetClienteById(id));
        if (cliente == null)
            return NotFound();
        
        return Ok(cliente);
    }

    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
    {
        var result = await mediator.Send(new GetClientesPaged(page, pageSize, search));
        
        // Agregar headers de paginación
        this.AddPaginationHeader(result);
        
        return Ok(result.Items);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCliente command)
    {
        var cliente = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, cliente);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCliente command)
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
        var result = await mediator.Send(new DeleteCliente(id));
        if (!result)
            return NotFound();

        return NoContent();
    }
}