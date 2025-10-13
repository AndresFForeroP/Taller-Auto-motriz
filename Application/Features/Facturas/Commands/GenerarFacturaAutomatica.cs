using Application.Common;
using Domain.Entities;
using MediatR;

namespace Application.Features.Facturas.Commands;

public record GenerarFacturaAutomatica(
    int OrdenServicioId
) : IRequest<PagedResult<Factura>>;