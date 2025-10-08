using System;
using Domain.Enums;

namespace Domain.Entities;

public class Documento
{
    public int Id { get; set; }
    public string? Numero { get; set; }
    public TipoDocumento TipoDocumento { get; set; }
    public Cliente? Cliente { get; set; }
}
