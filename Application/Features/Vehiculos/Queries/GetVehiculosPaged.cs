using Domain.Entities;
using MediatR;

namespace Application.Features.Vehiculos.Queries;

public sealed record GetVehiculosPaged(int Page = 1, int PageSize = 10, string? Search = null) : IRequest<(IEnumerable<Vehiculo> Items, int TotalCount)>;