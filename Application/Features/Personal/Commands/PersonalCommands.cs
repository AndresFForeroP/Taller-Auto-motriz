using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Features.Personal.Commands;

public record CreatePersonal(
    string Nombre,
    string Apellido,
    Rol Rol,
    string Email,
    string? Contrasenia = null,
    string? Telefono = null,
    decimal? Salario = null,
    DateTime? FechaIngreso = null
) : IRequest<Domain.Entities.Personal>;

public record UpdatePersonal(
    int Id,
    string Nombre,
    string Apellido,
    Rol Rol,
    string Email,
    string? Contrasenia = null,
    string? Telefono = null,
    decimal? Salario = null
) : IRequest<bool>;

public record DeletePersonal(int Id) : IRequest<bool>;