using Application.Features.OrdenesServicio.Commands;
using Application.Features.OrdenesServicio.Queries;
using Api.DTOs.OrdenesServicio;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Todos los endpoints requieren autenticación
public class OrdenesServicioController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var orden = await mediator.Send(new GetOrdenServicioById(id));
        if (orden == null)
            return NotFound();
        
        return Ok(orden);
    }

    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10,
        [FromQuery] EstadoOrdenServicio? estado = null, [FromQuery] int? clienteId = null, 
        [FromQuery] int? vehiculoId = null)
    {
        var result = await mediator.Send(new GetOrdenesServicioPaged(page, pageSize, estado, clienteId, vehiculoId));
        return Ok(result);
    }

    [HttpGet("cliente/{clienteId}")]
    public async Task<IActionResult> GetByCliente(int clienteId)
    {
        var ordenes = await mediator.Send(new GetOrdenesServicioByCliente(clienteId));
        return Ok(ordenes);
    }

    [HttpGet("vehiculo/{vehiculoId}")]
    public async Task<IActionResult> GetByVehiculo(int vehiculoId)
    {
        var ordenes = await mediator.Send(new GetOrdenesServicioByVehiculo(vehiculoId));
        return Ok(ordenes);
    }

    [HttpGet("estado/{estado}")]
    public async Task<IActionResult> GetByEstado(EstadoOrdenServicio estado)
    {
        var ordenes = await mediator.Send(new GetOrdenesServicioByEstado(estado));
        return Ok(ordenes);
    }

    [HttpGet("fecha-rango")]
    public async Task<IActionResult> GetByFechaRango([FromQuery] DateTime fechaInicio, [FromQuery] DateTime fechaFin)
    {
        var ordenes = await mediator.Send(new GetOrdenesServicioByFecha(fechaInicio, fechaFin));
        return Ok(ordenes);
    }

    [HttpPost]
    [EnableRateLimiting("ordenesServicio")]
    [Authorize(Roles = "Admin,Recepcionista")] // Solo Admin y Recepcionista pueden crear órdenes
    public async Task<IActionResult> Create([FromBody] CreateOrdenServicioDto dto)
    {
        var command = new CreateOrdenServicio(
            dto.ClienteId,
            dto.VehiculoId,
            dto.PersonalId,
            dto.TipoOrdenServicio,
            dto.Estado,
            dto.Descripcion,
            dto.FechaEstimadaEntrega,
            dto.MontoEstimado,
            dto.Observaciones
        );
        var orden = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = orden.Id }, orden);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Mecanico")] // Solo Admin y Mecánico pueden actualizar órdenes
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOrdenServicioDto dto)
    {
        var command = new UpdateOrdenServicio(
            id,
            dto.ClienteId,
            dto.VehiculoId,
            dto.PersonalId,
            dto.TipoOrdenServicio,
            dto.Estado,
            dto.Descripcion,
            dto.FechaEstimadaEntrega,
            dto.FechaEntrega,
            dto.MontoEstimado,
            dto.MontoFinal,
            dto.Observaciones
        );
        var result = await mediator.Send(command);
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpPatch("{id}/estado")]
    [Authorize(Roles = "Admin,Mecanico")] // Solo Admin y Mecánico pueden cambiar estado
    public async Task<IActionResult> UpdateEstado(int id, [FromBody] EstadoOrdenServicio estado)
    {
        var result = await mediator.Send(new UpdateEstadoOrdenServicio(id, estado));
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")] // Solo Admin puede eliminar órdenes
    public async Task<IActionResult> Delete(int id)
    {
        var result = await mediator.Send(new DeleteOrdenServicio(id));
        if (!result)
            return NotFound();

        return NoContent();
    }
}