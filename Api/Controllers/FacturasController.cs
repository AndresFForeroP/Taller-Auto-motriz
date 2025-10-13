using Application.Features.Facturas.Commands;
using Application.Features.Facturas.Queries;
using Api.DTOs.Facturas;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Todos los endpoints requieren autenticación
public class FacturasController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var factura = await mediator.Send(new GetFacturaById(id));
        if (factura == null)
            return NotFound();
        
        return Ok(factura);
    }

    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10, 
        [FromQuery] DateTime? fechaDesde = null, [FromQuery] DateTime? fechaHasta = null)
    {
        var result = await mediator.Send(new GetFacturasPaged(page, pageSize, fechaDesde, fechaHasta));
        return Ok(result);
    }

    [HttpGet("numero/{numero}")]
    public async Task<IActionResult> GetByNumero(string numero)
    {
        var factura = await mediator.Send(new GetFacturaByNumero(numero));
        if (factura == null)
            return NotFound();
        
        return Ok(factura);
    }

    [HttpGet("orden/{ordenId}")]
    public async Task<IActionResult> GetByOrdenServicio(int ordenId)
    {
        var factura = await mediator.Send(new GetFacturaByOrdenServicio(ordenId));
        if (factura == null)
            return NotFound();
        
        return Ok(factura);
    }

    [HttpGet("fecha-rango")]
    public async Task<IActionResult> GetByFechaRango([FromQuery] DateTime fechaDesde, [FromQuery] DateTime fechaHasta)
    {
        var facturas = await mediator.Send(new GetFacturasByFechaRango(fechaDesde, fechaHasta));
        return Ok(facturas);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Mecanico")] // Solo Admin y Mecánico pueden crear facturas
    public async Task<IActionResult> Create([FromBody] CreateFacturaDto dto)
    {
        var command = new CreateFactura(
            dto.OrdenServicioId,
            dto.Numero,
            dto.FechaEmision,
            dto.MontoTotal,
            dto.Iva,
            dto.Observaciones
        );
        var factura = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = factura.Id }, factura);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")] // Solo Admin puede actualizar facturas
    public async Task<IActionResult> Update(int id, [FromBody] UpdateFacturaDto dto)
    {
        var command = new UpdateFactura(
            id,
            dto.OrdenServicioId,
            dto.Numero,
            dto.FechaEmision,
            dto.MontoTotal,
            dto.Iva,
            dto.Observaciones
        );
        var result = await mediator.Send(command);
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")] // Solo Admin puede eliminar facturas
    public async Task<IActionResult> Delete(int id)
    {
        var result = await mediator.Send(new DeleteFactura(id));
        if (!result)
            return NotFound();

        return NoContent();
    }
}