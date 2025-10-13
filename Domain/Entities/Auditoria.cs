using System;
using Domain.Enums;

namespace Domain.Entities;

public class Auditoria
{
    public int Id { get; set; }
    public string? EntidadAfectada { get; set; }
    public TipoAccion TipoAccion { get; set; }
    public int? Id_Personal { get; set; }
    public DateTime MarcaTiempo { get; set; }
    public string? Detalle { get; set; }
    public Personal? Personal { get; set; }
}
