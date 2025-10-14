using Domain.Entities;
using MediatR;

namespace Application.Features.Vehiculos.Queries;

public sealed record GetVehiculoById(int Id) : IRequest<Vehiculo?>;