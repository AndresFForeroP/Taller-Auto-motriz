using AutoMapper;
using Api.DTOs.OrdenesServicio;
using Domain.Entities;

namespace Api.Mappings;

public class OrdenServicioProfile : Profile
{
    public OrdenServicioProfile()
    {
        // Entity to DTO
        CreateMap<OrdenServicio, OrdenServicioDto>()
            .ForMember(d => d.DiasTranscurridos, m => m.MapFrom(s => (DateTime.UtcNow - s.FechaCreacion).Days))
            .ForMember(d => d.EstaAtrasada, m => m.MapFrom(s => s.FechaEstimadaEntrega.HasValue && DateTime.UtcNow > s.FechaEstimadaEntrega.Value))
            .ForMember(d => d.MontoCalculado, m => m.MapFrom(s => s.MontoFinal ?? s.MontoEstimado ?? 0));

        // Create DTO to Entity
        CreateMap<CreateOrdenServicioDto, OrdenServicio>()
            .ConstructUsing(src => new OrdenServicio
            {
                ClienteId = src.ClienteId,
                VehiculoId = src.VehiculoId,
                PersonalId = src.PersonalId,
                TipoOrdenServicio = src.TipoOrdenServicio,
                Estado = src.Estado,
                Descripcion = src.Descripcion,
                FechaCreacion = DateTime.UtcNow,
                FechaEstimadaEntrega = src.FechaEstimadaEntrega,
                MontoEstimado = src.MontoEstimado,
                Observaciones = src.Observaciones
            });

        // Update DTO to Entity
        CreateMap<UpdateOrdenServicioDto, OrdenServicio>()
            .ConstructUsing(src => new OrdenServicio
            {
                ClienteId = src.ClienteId,
                VehiculoId = src.VehiculoId,
                PersonalId = src.PersonalId,
                TipoOrdenServicio = src.TipoOrdenServicio,
                Estado = src.Estado,
                Descripcion = src.Descripcion,
                FechaEstimadaEntrega = src.FechaEstimadaEntrega,
                FechaEntrega = src.FechaEntrega,
                MontoEstimado = src.MontoEstimado,
                MontoFinal = src.MontoFinal,
                Observaciones = src.Observaciones
            });
    }
}