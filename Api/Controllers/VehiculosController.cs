using Application.Features.Vehiculos.Commands;
using Application.Features.Vehiculos.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehiculosController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var vehiculo = await mediator.Send(new GetVehiculoById(id));
        if (vehiculo == null)
            return NotFound();
        
        return Ok(vehiculo);
    }

    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
    {
        var result = await mediator.Send(new GetVehiculosPaged(page, pageSize, search));
        return Ok(new
        {
            Items = result.Items,
            TotalCount = result.TotalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    [HttpGet("vin/{vin}")]
    public async Task<IActionResult> GetByVin(string vin)
    {
        var vehiculo = await mediator.Send(new GetVehiculoByVin(vin));
        if (vehiculo == null)
            return NotFound();
        
        return Ok(vehiculo);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVehiculo command)
    {
        var vehiculo = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = vehiculo.Id }, vehiculo);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateVehiculo command)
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
        var result = await mediator.Send(new DeleteVehiculo(id));
        if (!result)
            return NotFound();

        return NoContent();
    }
}