using Application.Abstractions;
using Domain.Entities;
using MediatR;

namespace Application.Features.Clientes.Queries;

public sealed class GetClienteByDocumentoHandler(IClienteRepository clienteRepository) 
    : IRequestHandler<GetClienteByDocumento, Cliente?>
{
    public async Task<Cliente?> Handle(GetClienteByDocumento request, CancellationToken cancellationToken)
    {
        return await clienteRepository.GetByDocumentoAsync(request.NumeroDocumento, cancellationToken);
    }
}