using Domain.Enums;

namespace Api.DTOs.Documentos;

public record UpdateDocumentoDto(
    string Numero,
    TipoDocumento TipoDocumento
);