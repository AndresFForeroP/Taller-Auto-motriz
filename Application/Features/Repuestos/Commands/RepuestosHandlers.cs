using Application.Abstractions;
using Domain.Entities;
using MediatR;

namespace Application.Features.Repuestos.Commands;

public sealed class CreateRepuestoHandler(IRepuestoRepository repo) : IRequestHandler<CreateRepuesto, Repuesto>
{
    public async Task<Repuesto> Handle(CreateRepuesto request, CancellationToken cancellationToken)
    {
        var repuesto = new Repuesto
        {
            Nombre = request.Nombre,
            CodigoRepuesto = request.CodigoRepuesto,
            Descripcion = request.Descripcion,
            Precio = request.Precio,
            StockMinimo = request.StockMinimo,
            StockActual = request.StockActual,
            Marca = request.Marca,
            Modelo = request.Modelo,
            Categoria = request.Categoria
        };

        return await repo.AddAsync(repuesto, cancellationToken);
    }
}

public sealed class UpdateRepuestoHandler(IRepuestoRepository repo) : IRequestHandler<UpdateRepuesto, bool>
{
    public async Task<bool> Handle(UpdateRepuesto request, CancellationToken cancellationToken)
    {
        var repuesto = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (repuesto == null)
            return false;

        repuesto.Nombre = request.Nombre;
        repuesto.CodigoRepuesto = request.CodigoRepuesto;
        repuesto.Descripcion = request.Descripcion;
        repuesto.Precio = request.Precio;
        repuesto.StockMinimo = request.StockMinimo;
        repuesto.StockActual = request.StockActual;
        repuesto.Marca = request.Marca;
        repuesto.Modelo = request.Modelo;
        repuesto.Categoria = request.Categoria;

        await repo.UpdateAsync(repuesto, cancellationToken);
        return true;
    }
}

public sealed class ActualizarStockRepuestoHandler(IRepuestoRepository repo) : IRequestHandler<ActualizarStockRepuesto, bool>
{
    public async Task<bool> Handle(ActualizarStockRepuesto request, CancellationToken cancellationToken)
    {
        var repuesto = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (repuesto == null)
            return false;

        repuesto.StockActual = request.NuevoStock;
        await repo.UpdateAsync(repuesto, cancellationToken);
        return true;
    }
}

public sealed class DeleteRepuestoHandler(IRepuestoRepository repo) : IRequestHandler<DeleteRepuesto, bool>
{
    public async Task<bool> Handle(DeleteRepuesto request, CancellationToken cancellationToken)
    {
        var repuesto = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (repuesto == null)
            return false;

        await repo.RemoveAsync(repuesto, cancellationToken);
        return true;
    }
}