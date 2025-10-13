using Domain.Entities;
using MediatR;

namespace Application.Features.Repuestos.Commands;

public record CreateRepuesto(
    string Nombre,
    string CodigoRepuesto,
    string? Descripcion,
    decimal Precio,
    int StockMinimo,
    int StockActual,
    string? Marca = null,
    string? Modelo = null,
    string? Categoria = null
) : IRequest<Repuesto>;

public record UpdateRepuesto(
    int Id,
    string Nombre,
    string CodigoRepuesto,
    string? Descripcion,
    decimal Precio,
    int StockMinimo,
    int StockActual,
    string? Marca = null,
    string? Modelo = null,
    string? Categoria = null
) : IRequest<bool>;

public record ActualizarStockRepuesto(int Id, int NuevoStock) : IRequest<bool>;

public record DeleteRepuesto(int Id) : IRequest<bool>;