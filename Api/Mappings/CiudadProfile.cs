using AutoMapper;
using Api.DTOs.Ciudades;
using Domain.Entities;

namespace Api.Mappings;

public class CiudadProfile : Profile
{
    public CiudadProfile()
    {
        // Entidad a DTO
        CreateMap<Ciudad, CiudadDto>()
            .ForMember(d => d.Nombre, m => m.MapFrom(s => s.NombreCiudad))
            .ForMember(d => d.DepartamentoId, m => m.MapFrom(s => s.Id_Departamento))
            .ForMember(d => d.NombreDepartamento, m => m.MapFrom(s => s.Departamento != null ? s.Departamento.NombreDepartamento : ""))
            .ForMember(d => d.NombrePais, m => m.MapFrom(s => 
                s.Departamento != null && s.Departamento.Pais != null ? s.Departamento.Pais.NombrePais : ""));

        // Crear DTO a Entidad
        CreateMap<CreateCiudadDto, Ciudad>()
            .ConstructUsing(src => new Ciudad
            {
                NombreCiudad = src.NombreCiudad,
                Id_Departamento = src.IdDepartamento
            });

        // Actualizar DTO a Entidad
        CreateMap<UpdateCiudadDto, Ciudad>()
            .ConstructUsing(src => new Ciudad
            {
                NombreCiudad = src.NombreCiudad,
                Id_Departamento = src.IdDepartamento
            });
    }
}