using AutoMapper;
using Api.DTOs.Vehiculos;
using Domain.Entities;
using Domain.ValueObjects;

namespace Api.Mappings;

public class VehiculoProfile : Profile
{
    public VehiculoProfile()
    {
        // Entidad a DTO
        CreateMap<Vehiculo, VehiculoDto>()
            .ForMember(d => d.Vin, m => m.MapFrom(s => s.Vin.Value));

        // Crear DTO a Entidad
        CreateMap<CreateVehiculoDto, Vehiculo>()
            .ConstructUsing(src => new Vehiculo
            {
                TipoVehiculo = src.TipoVehiculo,
                Marca = src.Marca,
                Modelo = src.Modelo,
                Año = src.Año,
                Vin = new Vin(src.Vin),
                Color = src.Color,
                NumeroPlaca = src.NumeroPlaca
            });

        // Actualizar DTO a Entidad
        CreateMap<UpdateVehiculoDto, Vehiculo>()
            .ConstructUsing(src => new Vehiculo
            {
                TipoVehiculo = src.TipoVehiculo,
                Marca = src.Marca,
                Modelo = src.Modelo,
                Año = src.Año,
                Vin = new Vin(src.Vin),
                Color = src.Color,
                NumeroPlaca = src.NumeroPlaca
            });
    }
}