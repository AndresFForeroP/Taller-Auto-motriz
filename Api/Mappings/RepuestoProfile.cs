using AutoMapper;
using Api.DTOs.Repuestos;
using Domain.Entities;

namespace Api.Mappings;

public class RepuestoProfile : Profile
{
    public RepuestoProfile()
    {
        // Entidad a DTO - Agrega campos calculados
        CreateMap<Repuesto, RepuestoDto>()
            .ForMember(d => d.ValorInventario, m => m.MapFrom(s => s.Precio * s.StockActual))
            .ForMember(d => d.EstaBajoMinimo, m => m.MapFrom(s => s.StockActual <= s.StockMinimo))
            .ForMember(d => d.PorcentajeStock, m => m.MapFrom(s => s.StockMinimo > 0 ? (s.StockActual * 100) / s.StockMinimo : 0))
            .ForMember(d => d.NivelStock, m => m.MapFrom(s => 
                s.StockActual <= 0 ? "Sin Stock" :
                s.StockActual <= s.StockMinimo ? "Bajo" :
                s.StockActual <= s.StockMinimo * 2 ? "Normal" : "Alto"));

        // Crear DTO a Entidad
        CreateMap<CreateRepuestoDto, Repuesto>()
            .ConstructUsing(src => new Repuesto
            {
                Nombre = src.Nombre,
                CodigoRepuesto = src.CodigoRepuesto,
                Descripcion = src.Descripcion,
                Precio = src.Precio,
                StockMinimo = src.StockMinimo,
                StockActual = src.StockActual,
                Marca = src.Marca,
                Modelo = src.Modelo,
                Categoria = src.Categoria
            });

        // Actualizar DTO a Entidad
        CreateMap<UpdateRepuestoDto, Repuesto>()
            .ConstructUsing(src => new Repuesto
            {
                Nombre = src.Nombre,
                CodigoRepuesto = src.CodigoRepuesto,
                Descripcion = src.Descripcion,
                Precio = src.Precio,
                StockMinimo = src.StockMinimo,
                StockActual = src.StockActual,
                Marca = src.Marca,
                Modelo = src.Modelo,
                Categoria = src.Categoria
            });
    }
}