using Application.Common;
using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Features.OrdenesServicio.Commands;

public record OrdenServicioRequest(
    int VehiculoId,
    int PersonalId,
    TipoOrdenServicio TipoOrdenServicio,
    string Descripcion,
    decimal ValorManoObra
);

public record CrearOrdenServicioConLogica(
    OrdenServicioRequest OrdenServicio,
    List<int> RepuestosIds
) : IRequest<PagedResult<OrdenServicio>>;