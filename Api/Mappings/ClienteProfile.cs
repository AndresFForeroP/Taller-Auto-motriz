using AutoMapper;
using Api.DTOs.Clientes;
using Domain.Entities;
using Domain.ValueObjects;

namespace Api.Mappings;

public class ClienteProfile : Profile
{
    public ClienteProfile()
    {
        // Entity to DTO
        CreateMap<Cliente, ClienteDto>()
            .ForMember(d => d.Email, m => m.MapFrom(s => s.Email.Value))
            .ForMember(d => d.IdDireccion, m => m.MapFrom(s => s.Id_Direccion))
            .ForMember(d => d.IdDocumento, m => m.MapFrom(s => s.Id_Documento));

        // Create DTO to Entity
        CreateMap<CreateClienteDto, Cliente>()
            .ConstructUsing(src => new Cliente
            {
                Nombre = src.Nombre,
                Apellido = src.Apellido,
                Email = new Email(src.Email),
                Telefono = src.Telefono,
                Id_Direccion = src.IdDireccion,
                Id_Documento = src.IdDocumento,
                FechaRegistro = DateTime.UtcNow
            });

        // Update DTO to Entity
        CreateMap<UpdateClienteDto, Cliente>()
            .ConstructUsing(src => new Cliente
            {
                Nombre = src.Nombre,
                Apellido = src.Apellido,
                Email = new Email(src.Email),
                Telefono = src.Telefono,
                Id_Direccion = src.IdDireccion,
                Id_Documento = src.IdDocumento
            });
    }
}