using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Features.Documentos.Queries;

public record GetDocumentoById(int Id) : IRequest<Documento?>;

public record GetDocumentos() : IRequest<IEnumerable<Documento>>;

public record GetDocumentoByNumero(string Numero) : IRequest<Documento?>;

public record GetDocumentosByTipo(TipoDocumento Tipo) : IRequest<IEnumerable<Documento>>;

public record GetDocumentosByCliente(int ClienteId) : IRequest<IEnumerable<Documento>>;