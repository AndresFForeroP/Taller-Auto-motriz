using AutoMapper;
using Api.DTOs.Documentos;
using Domain.Entities;

namespace Api.Mappings;

public class DocumentoProfile : Profile
{
    public DocumentoProfile()
    {
        // Entidad a DTO
        CreateMap<Documento, DocumentoDto>()
            .ForMember(d => d.TipoDocumentoTexto, m => m.MapFrom(s => s.TipoDocumento.ToString()));

        // Crear DTO a Entidad
        CreateMap<CreateDocumentoDto, Documento>()
            .ConstructUsing(src => new Documento
            {
                Numero = src.Numero,
                TipoDocumento = src.TipoDocumento
            });

        // Actualizar DTO a Entidad
        CreateMap<UpdateDocumentoDto, Documento>()
            .ConstructUsing(src => new Documento
            {
                Numero = src.Numero,
                TipoDocumento = src.TipoDocumento
            });
    }
}