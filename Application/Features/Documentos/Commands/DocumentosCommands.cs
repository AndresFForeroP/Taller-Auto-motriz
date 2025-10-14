using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Features.Documentos.Commands;

public record CreateDocumento(string Numero, TipoDocumento TipoDocumento) : IRequest<Documento>;

public record UpdateDocumento(int Id, string Numero, TipoDocumento TipoDocumento) : IRequest<bool>;

public record DeleteDocumento(int Id) : IRequest<bool>;