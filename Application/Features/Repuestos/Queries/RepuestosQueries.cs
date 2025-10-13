using Domain.Entities;
using MediatR;
using Application.Common;

namespace Application.Features.Repuestos.Queries;

public record GetRepuestoById(int Id) : IRequest<Repuesto?>;

public record GetRepuestosPaged(int PageNumber, int PageSize, string? Search = null, string? Categoria = null) : IRequest<PagedResult<Repuesto>>;

public record GetRepuestoByCodigo(string CodigoRepuesto) : IRequest<Repuesto?>;

public record GetRepuestosStockBajo() : IRequest<IEnumerable<Repuesto>>;

public record GetRepuestosByCategoria(string Categoria) : IRequest<IEnumerable<Repuesto>>;