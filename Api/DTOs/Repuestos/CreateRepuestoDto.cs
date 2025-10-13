namespace Api.DTOs.Repuestos;

public record CreateRepuestoDto(
    string Nombre,
    string CodigoRepuesto,
    string? Descripcion,
    decimal Precio,
    int StockMinimo,
    int StockActual,
    string? Marca,
    string? Modelo,
    string? Categoria
);