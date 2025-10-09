using Application.Abstractions;
using Domain.ValueObjects;
using MediatR;

namespace Application.Features.Clientes.Commands;

public sealed class UpdateClienteHandler(IClienteRepository repo) : IRequestHandler<UpdateCliente, bool>
{
    public async Task<bool> Handle(UpdateCliente req, CancellationToken ct)
    {
        var cliente = await repo.GetByIdAsync(req.Id, ct);
        if (cliente == null) return false;

        // Verificar si el email cambió y no está duplicado
        if (cliente.Email?.Value != req.EmailValue)
        {
            if (await repo.ExistsEmailAsync(req.EmailValue, ct))
                throw new InvalidOperationException("Email ya existe");
        }

        cliente.Nombre = req.Nombre;
        cliente.Apellido = req.Apellido;
        cliente.Email = new Email(req.EmailValue);
        cliente.Telefono = req.Telefono;

        await repo.UpdateAsync(cliente, ct);
        return true;
    }
}