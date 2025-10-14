using Domain.Entities;
using MediatR;

namespace Application.Features.Departamentos.Commands;

public record CreateDepartamento(int IdPais, string NombreDepartamento) : IRequest<Departamento>;

public record UpdateDepartamento(int Id, int IdPais, string NombreDepartamento) : IRequest<bool>;

public record DeleteDepartamento(int Id) : IRequest<bool>;