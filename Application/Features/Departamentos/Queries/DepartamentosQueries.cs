using Domain.Entities;
using MediatR;

namespace Application.Features.Departamentos.Queries;

public record GetDepartamentoById(int Id) : IRequest<Departamento?>;

public record GetDepartamentos() : IRequest<IEnumerable<Departamento>>;

public record GetDepartamentosByPais(int PaisId) : IRequest<IEnumerable<Departamento>>;