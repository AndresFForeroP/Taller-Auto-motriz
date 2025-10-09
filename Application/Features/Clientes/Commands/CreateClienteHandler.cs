using Application.Abstractions;
using Domain.Entities;
using Domain.ValueObjects;
using MediatR;

namespace Application.Features.Clientes.Commands;

public sealed class CreateClienteHandler(IClienteRepository repo) : IRequestHandler<CreateCliente, Cliente>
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
            Contrasenia = req.Password != null ? BCrypt.Net.BCrypt.HashPassword(req.Password) : null
        };

        return await repo.AddAsync(cliente, ct);
    }
}