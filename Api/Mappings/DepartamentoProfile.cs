using AutoMapper;
using Api.DTOs.Departamentos;
using Domain.Entities;

namespace Api.Mappings;

public class DepartamentoProfile : Profile
{
    public DepartamentoProfile()
    {
        // Entidad a DTO
        CreateMap<Departamento, DepartamentoDto>()
            .ForMember(d => d.Nombre, m => m.MapFrom(s => s.NombreDepartamento))
            .ForMember(d => d.PaisId, m => m.MapFrom(s => s.Id_Pais))
            .ForMember(d => d.NombrePais, m => m.MapFrom(s => s.Pais != null ? s.Pais.NombrePais : ""))
            .ForMember(d => d.CantidadCiudades, m => m.MapFrom(s => s.Ciudades != null ? s.Ciudades.Count : 0));

        // Crear DTO a Entidad
        CreateMap<CreateDepartamentoDto, Departamento>()
            .ConstructUsing(src => new Departamento
            {
                NombreDepartamento = src.NombreDepartamento,
                Id_Pais = src.IdPais
            });

        // Actualizar DTO a Entidad
        CreateMap<UpdateDepartamentoDto, Departamento>()
            .ConstructUsing(src => new Departamento
            {
                NombreDepartamento = src.NombreDepartamento,
                Id_Pais = src.IdPais
            });
    }
}