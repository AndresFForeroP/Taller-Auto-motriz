using AutoMapper;
using Api.DTOs.Departamentos;
using Domain.Entities;

namespace Api.Mappings;

public class DepartamentoProfile : Profile
{
    public DepartamentoProfile()
    {
        // Entity to DTO
        CreateMap<Departamento, DepartamentoDto>()
            .ForMember(d => d.Nombre, m => m.MapFrom(s => s.NombreDepartamento))
            .ForMember(d => d.PaisId, m => m.MapFrom(s => s.Id_Pais))
            .ForMember(d => d.NombrePais, m => m.MapFrom(s => s.Pais != null ? s.Pais.NombrePais : ""))
            .ForMember(d => d.CantidadCiudades, m => m.MapFrom(s => s.Ciudades != null ? s.Ciudades.Count : 0));

        // Create DTO to Entity
        CreateMap<CreateDepartamentoDto, Departamento>()
            .ConstructUsing(src => new Departamento
            {
                NombreDepartamento = src.NombreDepartamento,
                Id_Pais = src.IdPais
            });

        // Update DTO to Entity
        CreateMap<UpdateDepartamentoDto, Departamento>()
            .ConstructUsing(src => new Departamento
            {
                NombreDepartamento = src.NombreDepartamento,
                Id_Pais = src.IdPais
            });
    }
}