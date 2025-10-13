using Domain.Enums;

namespace Api.DTOs.Documentos;

public record DocumentoDto(
    int Id,
    string Numero,
    TipoDocumento TipoDocumento,
    string TipoDocumentoTexto
);