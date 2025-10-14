using Domain.Entities;
using MediatR;

namespace Application.Features.Paises.Commands;

public record CreatePais(string NombrePais, string? Prefijo) : IRequest<Pais>;

public record UpdatePais(int Id, string NombrePais, string? Prefijo) : IRequest<bool>;

public record DeletePais(int Id) : IRequest<bool>;