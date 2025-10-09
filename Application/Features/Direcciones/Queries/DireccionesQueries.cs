using Domain.Entities;
using MediatR;

namespace Application.Features.Direcciones.Queries;

public record GetDireccionById(int Id) : IRequest<Direccion?>;

public record GetDirecciones() : IRequest<IEnumerable<Direccion>>;

public record GetDireccionesByCiudad(int CiudadId) : IRequest<IEnumerable<Direccion>>;

public record GetDireccionesByCliente(int ClienteId) : IRequest<IEnumerable<Direccion>>;