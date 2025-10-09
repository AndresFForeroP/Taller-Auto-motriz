using Domain.Entities;
using MediatR;

namespace Application.Features.Ciudades.Commands;

public record CreateCiudad(int IdDepartamento, string NombreCiudad) : IRequest<Ciudad>;

public record UpdateCiudad(int Id, int IdDepartamento, string NombreCiudad) : IRequest<bool>;

public record DeleteCiudad(int Id) : IRequest<bool>;