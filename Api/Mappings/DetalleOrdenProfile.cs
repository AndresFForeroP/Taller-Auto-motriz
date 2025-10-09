using AutoMapper;
using Api.DTOs.DetallesOrden;
using Domain.Entities;

namespace Api.Mappings;

public class DetalleOrdenProfile : Profile
{
    public DetalleOrdenProfile()
    {
        // Entity to DTO - Agrega campos calculados
        CreateMap<DetalleOrden, DetalleOrdenDto>()
            .ForMember(d => d.OrdenServicioId, m => m.MapFrom(s => s.Id_OrdenServicio))
            .ForMember(d => d.RepuestoId, m => m.MapFrom(s => s.Id_Repuesto))
            .ForMember(d => d.PrecioUnitario, m => m.MapFrom(s => s.Precio))
            .ForMember(d => d.SubTotal, m => m.MapFrom(s => s.Cantidad * s.Precio))
            .ForMember(d => d.NombreRepuesto, m => m.MapFrom(s => s.Repuesto != null ? s.Repuesto.Nombre : ""))
            .ForMember(d => d.CodigoRepuesto, m => m.MapFrom(s => s.Repuesto != null ? s.Repuesto.CodigoRepuesto : ""));

                // Create DTO to Entity
        CreateMap<CreateDetalleOrdenDto, DetalleOrden>()
            .ForMember(dest => dest.Id_OrdenServicio, opt => opt.MapFrom(src => src.IdOrdenServicio))
            .ForMember(dest => dest.Id_Repuesto, opt => opt.MapFrom(src => src.IdRepuesto))
            .ForMember(dest => dest.Cantidad, opt => opt.MapFrom(src => src.Cantidad))
            .ForMember(dest => dest.Precio, opt => opt.MapFrom(src => src.Precio))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Repuesto, opt => opt.Ignore())
            .ForMember(dest => dest.OrdenServicio, opt => opt.Ignore());

        // Update DTO to Entity
        CreateMap<UpdateDetalleOrdenDto, DetalleOrden>()
            .ForMember(dest => dest.Cantidad, opt => opt.MapFrom(src => src.Cantidad))
            .ForMember(dest => dest.Precio, opt => opt.MapFrom(src => src.Precio))
            .ForMember(dest => dest.Repuesto, opt => opt.Ignore())
            .ForMember(dest => dest.OrdenServicio, opt => opt.Ignore());
    }
}