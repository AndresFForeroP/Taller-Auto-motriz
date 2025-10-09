using AutoMapper;
using Api.DTOs.Personal;
using Domain.Entities;
using Domain.ValueObjects;

namespace Api.Mappings;

public class PersonalProfile : Profile
{
    public PersonalProfile()
    {
        // Entity to DTO - Oculta la contraseña por seguridad
        CreateMap<Personal, PersonalDto>()
            .ForMember(d => d.Email, m => m.MapFrom(s => s.Email.Value))
            .ForMember(d => d.TiempoEnEmpresa, m => m.MapFrom(s => (DateTime.UtcNow - s.FechaIngreso).Days))
            .ForMember(d => d.EsActivo, m => m.MapFrom(s => s.Salario.HasValue && s.Salario > 0));

        // Create DTO to Entity
        CreateMap<CreatePersonalDto, Personal>()
            .ConstructUsing(src => new Personal
            {
                Nombre = src.Nombre,
                Apellido = src.Apellido,
                Rol = src.Rol,
                Email = new Email(src.Email),
                Contrasenia = src.Contrasenia, // Se hashearía en el servicio
                Telefono = src.Telefono,
                Salario = src.Salario,
                FechaIngreso = src.FechaIngreso ?? DateTime.UtcNow
            });

        // Update DTO to Entity
        CreateMap<UpdatePersonalDto, Personal>()
            .ConstructUsing(src => new Personal
            {
                Nombre = src.Nombre,
                Apellido = src.Apellido,
                Rol = src.Rol,
                Email = new Email(src.Email),
                Contrasenia = src.Contrasenia, // Se hashearía en el servicio
                Telefono = src.Telefono,
                Salario = src.Salario
            });
    }
}