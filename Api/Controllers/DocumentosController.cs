using Application.Features.Documentos.Commands;
using Application.Features.Documentos.Queries;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentosController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var documento = await mediator.Send(new GetDocumentoById(id));
        if (documento == null)
            return NotFound();
        
        return Ok(documento);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var documentos = await mediator.Send(new GetDocumentos());
        return Ok(documentos);
    }

    [HttpGet("numero/{numero}")]
    public async Task<IActionResult> GetByNumero(string numero)
    {
        var documento = await mediator.Send(new GetDocumentoByNumero(numero));
        if (documento == null)
            return NotFound();
        
        return Ok(documento);
    }

    [HttpGet("tipo/{tipo}")]
    public async Task<IActionResult> GetByTipo(TipoDocumento tipo)
    {
        var documentos = await mediator.Send(new GetDocumentosByTipo(tipo));
        return Ok(documentos);
    }

    [HttpGet("cliente/{clienteId}")]
    public async Task<IActionResult> GetByCliente(int clienteId)
    {
        var documentos = await mediator.Send(new GetDocumentosByCliente(clienteId));
        return Ok(documentos);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDocumento command)
    {
        var documento = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = documento.Id }, documento);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDocumento command)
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
        var result = await mediator.Send(new DeleteDocumento(id));
        if (!result)
            return NotFound();

        return NoContent();
    }
}