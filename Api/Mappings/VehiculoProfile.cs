using AutoMapper;
using Api.DTOs.Vehiculos;
using Domain.Entities;
using Domain.ValueObjects;

namespace Api.Mappings;

public class VehiculoProfile : Profile
{
    public VehiculoProfile()
    {
        // Entity to DTO
        CreateMap<Vehiculo, VehiculoDto>()
            .ForMember(d => d.Vin, m => m.MapFrom(s => s.Vin.Value));

        // Create DTO to Entity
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

        // Update DTO to Entity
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