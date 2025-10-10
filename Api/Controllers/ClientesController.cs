using Application.Features.Clientes.Commands;
using Application.Features.Clientes.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Api.Extensions;

namespace Api.Controllers;

// Query + handler added to fix missing GetClienteByDocumento type
public record GetClienteByDocumento(string Documento) : IRequest<object?>;

public class GetClienteByDocumentoHandler : IRequestHandler<GetClienteByDocumento, object?>
{
    public Task<object?> Handle(GetClienteByDocumento request, CancellationToken cancellationToken)
    {
        // TODO: Implement real lookup by documento
        return Task.FromResult<object?>(null);
    }
}

[ApiController]
[Route("api/[controller]")]
[Authorize] // Todos los endpoints requieren autenticación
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

    [HttpGet("buscar")]
    public async Task<IActionResult> GetByDocumento([FromQuery] string documento)
    {
        if (string.IsNullOrEmpty(documento))
            return BadRequest("El número de documento es requerido");

        var cliente = await mediator.Send(new GetClienteByDocumento(documento));
        if (cliente == null)
            return NotFound($"No se encontró un cliente con el documento: {documento}");
        
        return Ok(cliente);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Recepcionista")] // Solo Admin y Recepcionista pueden crear clientes
    public async Task<IActionResult> Create([FromBody] CreateCliente command)
    {
        var cliente = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, cliente);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")] // Solo Admin puede actualizar clientes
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
    [Authorize(Roles = "Admin")] // Solo Admin puede eliminar clientes
    public async Task<IActionResult> Delete(int id)
    {
        var result = await mediator.Send(new DeleteCliente(id));
        if (!result)
            return NotFound();

        return NoContent();
    }
}