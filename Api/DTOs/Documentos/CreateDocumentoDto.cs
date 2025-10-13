using Domain.Enums;

namespace Api.DTOs.Documentos;

public record CreateDocumentoDto(
    string Numero,
    TipoDocumento TipoDocumento
);