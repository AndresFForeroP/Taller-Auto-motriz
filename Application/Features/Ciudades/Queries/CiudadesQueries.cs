using Domain.Entities;
using MediatR;

namespace Application.Features.Ciudades.Queries;

public record GetCiudadById(int Id) : IRequest<Ciudad?>;

public record GetCiudades() : IRequest<IEnumerable<Ciudad>>;

public record GetCiudadesByDepartamento(int DepartamentoId) : IRequest<IEnumerable<Ciudad>>;