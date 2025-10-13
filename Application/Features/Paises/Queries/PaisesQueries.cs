using Domain.Entities;
using MediatR;

namespace Application.Features.Paises.Queries;

public record GetPaisById(int Id) : IRequest<Pais?>;

public record GetPaises() : IRequest<IEnumerable<Pais>>;

public record GetPaisByNombre(string Nombre) : IRequest<Pais?>;