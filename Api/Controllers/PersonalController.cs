using Application.Features.Personal.Commands;
using Application.Features.Personal.Queries;
using Api.DTOs.Personal;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonalController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var personal = await mediator.Send(new GetPersonalById(id));
        if (personal == null)
            return NotFound();
        
        return Ok(personal);
    }

    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null, [FromQuery] Rol? rol = null)
    {
        var result = await mediator.Send(new GetPersonalPaged(page, pageSize, search, rol));
        return Ok(result);
    }

    [HttpGet("rol/{rol}")]
    public async Task<IActionResult> GetByRol(Rol rol)
    {
        var personal = await mediator.Send(new GetPersonalByRol(rol));
        return Ok(personal);
    }

    [HttpGet("email/{email}")]
    public async Task<IActionResult> GetByEmail(string email)
    {
        var personal = await mediator.Send(new GetPersonalByEmail(email));
        if (personal == null)
            return NotFound();
        
        return Ok(personal);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePersonalDto dto)
    {
        var command = new CreatePersonal(
            dto.Nombre,
            dto.Apellido,
            dto.Rol,
            dto.Email,
            dto.Contrasenia,
            dto.Telefono,
            dto.Salario,
            dto.FechaIngreso
        );
        var personal = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = personal.Id }, personal);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePersonalDto dto)
    {
        var command = new UpdatePersonal(
            id,
            dto.Nombre,
            dto.Apellido,
            dto.Rol,
            dto.Email,
            dto.Contrasenia,
            dto.Telefono,
            dto.Salario
        );
        var result = await mediator.Send(command);
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await mediator.Send(new DeletePersonal(id));
        if (!result)
            return NotFound();

        return NoContent();
    }
}