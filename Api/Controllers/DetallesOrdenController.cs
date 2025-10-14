using Application.Features.DetallesOrden.Commands;
using Application.Features.DetallesOrden.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DetallesOrdenController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var detalle = await mediator.Send(new GetDetalleOrdenById(id));
        if (detalle == null)
            return NotFound();
        
        return Ok(detalle);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var detalles = await mediator.Send(new GetDetallesOrden());
        return Ok(detalles);
    }

    [HttpGet("orden/{ordenId}")]
    public async Task<IActionResult> GetByOrden(int ordenId)
    {
        var detalles = await mediator.Send(new GetDetallesOrdenByOrdenServicio(ordenId));
        return Ok(detalles);
    }

    [HttpGet("repuesto/{repuestoId}")]
    public async Task<IActionResult> GetByRepuesto(string repuestoId)
    {
        var detalles = await mediator.Send(new GetDetallesOrdenByRepuesto(repuestoId));
        return Ok(detalles);
    }

    [HttpGet("orden/{ordenId}/total")]
    public async Task<IActionResult> GetTotalByOrden(int ordenId)
    {
        var total = await mediator.Send(new GetTotalDetallesByOrden(ordenId));
        return Ok(new { Total = total });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDetalleOrden command)
    {
        var detalle = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = detalle.Id }, detalle);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDetalleOrden command)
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
        var result = await mediator.Send(new DeleteDetalleOrden(id));
        if (!result)
            return NotFound();

        return NoContent();
    }
}