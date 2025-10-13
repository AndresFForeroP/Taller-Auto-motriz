using Domain.Entities;
using MediatR;

namespace Application.Features.Vehiculos.Queries;

public sealed record GetVehiculoByVin(string Vin) : IRequest<Vehiculo?>;