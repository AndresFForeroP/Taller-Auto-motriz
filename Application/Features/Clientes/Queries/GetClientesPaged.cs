using Domain.Entities;
using MediatR;

namespace Application.Features.Clientes.Queries;

public sealed record GetClientesPaged(int Page = 1, int PageSize = 10, string? Search = null) : IRequest<(IEnumerable<Cliente> Items, int TotalCount)>;