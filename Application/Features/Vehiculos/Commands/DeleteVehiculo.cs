using MediatR;

namespace Application.Features.Vehiculos.Commands;

public sealed record DeleteVehiculo(int Id) : IRequest<bool>;