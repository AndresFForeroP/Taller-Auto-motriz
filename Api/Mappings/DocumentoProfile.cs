using AutoMapper;
using Api.DTOs.Documentos;
using Domain.Entities;

namespace Api.Mappings;

public class DocumentoProfile : Profile
{
    public DocumentoProfile()
    {
        // Entity to DTO
        CreateMap<Documento, DocumentoDto>()
            .ForMember(d => d.TipoDocumentoTexto, m => m.MapFrom(s => s.TipoDocumento.ToString()));

        // Create DTO to Entity
        CreateMap<CreateDocumentoDto, Documento>()
            .ConstructUsing(src => new Documento
            {
                Numero = src.Numero,
                TipoDocumento = src.TipoDocumento
            });

        // Update DTO to Entity
        CreateMap<UpdateDocumentoDto, Documento>()
            .ConstructUsing(src => new Documento
            {
                Numero = src.Numero,
                TipoDocumento = src.TipoDocumento
            });
    }
}