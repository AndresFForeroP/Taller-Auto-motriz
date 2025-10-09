using Application.Abstractions;
using MediatR;

namespace Application.Features.Clientes.Commands;

public sealed class DeleteClienteHandler(IClienteRepository repo) : IRequestHandler<DeleteCliente, bool>
{
    public async Task<bool> Handle(DeleteCliente req, CancellationToken ct)
    {
        var cliente = await repo.GetByIdAsync(req.Id, ct);
        if (cliente == null) return false;

        // Validar que no tenga órdenes de servicio activas
        if (cliente.OrdenesServicios?.Any() == true)
            throw new InvalidOperationException("No se puede eliminar un cliente con órdenes de servicio");

        await repo.RemoveAsync(cliente, ct);
        return true;
    }
}