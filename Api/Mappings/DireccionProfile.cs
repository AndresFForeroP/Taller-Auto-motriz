using AutoMapper;
using Api.DTOs.Direcciones;
using Domain.Entities;
using Domain.ValueObjects;

namespace Api.Mappings;

public class DireccionProfile : Profile
{
    public DireccionProfile()
    {
        // Entidad a DTO - Incluye campos calculados de navegación
        CreateMap<Direccion, DireccionDto>()
            .ForMember(d => d.CiudadId, m => m.MapFrom(s => s.Id_Ciudad))
            .ForMember(d => d.TipoVia, m => m.MapFrom(s => "Calle")) // Valor por defecto
            .ForMember(d => d.NombreVia, m => m.MapFrom(s => s.Description ?? ""))
            .ForMember(d => d.Numero, m => m.MapFrom(s => s.NumeroDireccion != null ? s.NumeroDireccion.Value : ""))
            .ForMember(d => d.Barrio, m => m.MapFrom(s => "")) // Valor por defecto
            .ForMember(d => d.CodigoPostal, m => m.MapFrom(s => ""))
            .ForMember(d => d.Observaciones, m => m.MapFrom(s => s.Description))
            .ForMember(d => d.DireccionCompleta, m => m.MapFrom(s => s.Description ?? ""))
            .ForMember(d => d.NombreCiudad, m => m.MapFrom(s => s.Ciudad != null ? s.Ciudad.NombreCiudad : ""))
            .ForMember(d => d.NombreDepartamento, m => m.MapFrom(s => 
                s.Ciudad != null && s.Ciudad.Departamento != null ? s.Ciudad.Departamento.NombreDepartamento : ""));

        // Crear DTO a Entidad
        CreateMap<CreateDireccionDto, Direccion>()
            .ForMember(dest => dest.Id_Ciudad, opt => opt.MapFrom(src => src.IdCiudad))
            .ForMember(dest => dest.NumeroDireccion, opt => opt.MapFrom(src => 
                !string.IsNullOrEmpty(src.NumeroDireccion) ? NumeroDireccion.Create(src.NumeroDireccion) : null))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Ciudad, opt => opt.Ignore())
            .ForMember(dest => dest.Cliente, opt => opt.Ignore());

        // Actualizar DTO a Entidad
        CreateMap<UpdateDireccionDto, Direccion>()
            .ForMember(dest => dest.Id_Ciudad, opt => opt.MapFrom(src => src.IdCiudad))
            .ForMember(dest => dest.NumeroDireccion, opt => opt.MapFrom(src => 
                !string.IsNullOrEmpty(src.NumeroDireccion) ? NumeroDireccion.Create(src.NumeroDireccion) : null))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.Ciudad, opt => opt.Ignore())
            .ForMember(dest => dest.Cliente, opt => opt.Ignore());
    }
}