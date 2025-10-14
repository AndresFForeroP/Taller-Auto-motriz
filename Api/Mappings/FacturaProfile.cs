using AutoMapper;
using Api.DTOs.Facturas;
using Domain.Entities;

namespace Api.Mappings;

public class FacturaProfile : Profile
{
    public FacturaProfile()
    {
        // Entidad a DTO
        CreateMap<Factura, FacturaDto>()
            .ForMember(d => d.MontoSinIva, m => m.MapFrom(s => s.Iva.HasValue ? s.MontoTotal - s.Iva.Value : s.MontoTotal))
            .ForMember(d => d.MontoConIva, m => m.MapFrom(s => s.MontoTotal));

        // Crear DTO a Entidad
        CreateMap<CreateFacturaDto, Factura>()
            .ConstructUsing(src => new Factura
            {
                OrdenServicioId = src.OrdenServicioId,
                Numero = src.Numero,
                FechaEmision = src.FechaEmision,
                MontoTotal = src.MontoTotal,
                Iva = src.Iva,
                Observaciones = src.Observaciones
            });

        // Actualizar DTO a Entidad
        CreateMap<UpdateFacturaDto, Factura>()
            .ConstructUsing(src => new Factura
            {
                OrdenServicioId = src.OrdenServicioId,
                Numero = src.Numero,
                FechaEmision = src.FechaEmision,
                MontoTotal = src.MontoTotal,
                Iva = src.Iva,
                Observaciones = src.Observaciones
            });
    }
}