using AutoMapper;
using Api.DTOs.Paises;
using Domain.Entities;

namespace Api.Mappings;

public class PaisProfile : Profile
{
    public PaisProfile()
    {
        // Entidad a DTO
        CreateMap<Pais, PaisDto>()
            .ForMember(d => d.Nombre, m => m.MapFrom(s => s.NombrePais))
            .ForMember(d => d.CantidadDepartamentos, m => m.MapFrom(s => s.Departamentos != null ? s.Departamentos.Count : 0));

        // Crear DTO a Entidad
        CreateMap<CreatePaisDto, Pais>()
            .ForMember(dest => dest.NombrePais, opt => opt.MapFrom(src => src.NombrePais))
            .ForMember(dest => dest.Prefijo, opt => opt.MapFrom(src => src.Prefijo))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Departamentos, opt => opt.Ignore());

        // Actualizar DTO a Entidad
        CreateMap<UpdatePaisDto, Pais>()
            .ForMember(dest => dest.NombrePais, opt => opt.MapFrom(src => src.NombrePais))
            .ForMember(dest => dest.Prefijo, opt => opt.MapFrom(src => src.Prefijo))
            .ForMember(dest => dest.Departamentos, opt => opt.Ignore());
    }
}