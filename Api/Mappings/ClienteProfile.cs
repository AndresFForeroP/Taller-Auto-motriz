using AutoMapper;
using Api.DTOs.Clientes;
using Domain.Entities;
using Domain.ValueObjects;

namespace Api.Mappings;

public class ClienteProfile : Profile
{
    public ClienteProfile()
    {
        // Entidad a DTO
        CreateMap<Cliente, ClienteDto>()
            .ForMember(d => d.Email, m => m.MapFrom(s => s.Email.Value))
            .ForMember(d => d.IdDireccion, m => m.MapFrom(s => s.Id_Direccion))
            .ForMember(d => d.IdDocumento, m => m.MapFrom(s => s.Id_Documento));

        // Crear DTO a Entidad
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

        // Actualizar DTO a Entidad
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