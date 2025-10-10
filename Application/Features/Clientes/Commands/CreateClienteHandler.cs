using Application.Abstractions;
using Domain.Entities;
using Domain.ValueObjects;
using Domain.Enums;
using MediatR;

namespace Application.Features.Clientes.Commands;

public sealed class CreateClienteHandler(IClienteRepository repo, IUnitOfWork unitOfWork) : IRequestHandler<CreateCliente, Cliente>
{
    public async Task<Cliente> Handle(CreateCliente req, CancellationToken ct)
    {
        var email = new Email(req.EmailValue);
        
        var cliente = new Cliente
        {
            Nombre = req.Nombre,
            Apellido = req.Apellido,
            Email = email,
            Telefono = req.Telefono,
            Contrasenia = req.Contrasenia != null ? BCrypt.Net.BCrypt.HashPassword(req.Contrasenia) : null
        };

        // Si se proporciona información de documento, crearlo
        if (!string.IsNullOrEmpty(req.NumeroDocumento) && req.TipoDocumento.HasValue)
        {
            var documento = new Documento
            {
                Numero = req.NumeroDocumento,
                TipoDocumento = req.TipoDocumento.Value
            };
            
            cliente.Documento = documento;
        }

        var clienteCreado = await repo.AddAsync(cliente, ct);
        await unitOfWork.SaveAsync();
        
        return clienteCreado;
    }
}