using Domain.Entities;
using MediatR;

namespace Application.Features.Direcciones.Commands;

public record CreateDireccion(int IdCiudad, string? NumeroDireccion, string? Description) : IRequest<Direccion>;

public record UpdateDireccion(int Id, int IdCiudad, string? NumeroDireccion, string? Description) : IRequest<bool>;

public record DeleteDireccion(int Id) : IRequest<bool>;