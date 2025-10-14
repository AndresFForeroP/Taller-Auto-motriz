using Domain.Entities;
using Domain.Enums;
using MediatR;
using Application.Common;

namespace Application.Features.Personal.Queries;

public record GetPersonalById(int Id) : IRequest<Domain.Entities.Personal?>;

public record GetPersonalPaged(int PageNumber, int PageSize, string? Search = null, Rol? Rol = null) : IRequest<PagedResult<Domain.Entities.Personal>>;

public record GetPersonalByRol(Rol Rol) : IRequest<IEnumerable<Domain.Entities.Personal>>;

public record GetPersonalByEmail(string Email) : IRequest<Domain.Entities.Personal?>;