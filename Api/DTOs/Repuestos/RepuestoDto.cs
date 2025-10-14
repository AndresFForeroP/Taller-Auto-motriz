namespace Api.DTOs.Repuestos;

public record RepuestoDto(
    int Id,
    string Nombre,
    string CodigoRepuesto,
    string? Descripcion,
    decimal Precio,
    int StockMinimo,
    int StockActual,
    string? Marca,
    string? Modelo,
    string? Categoria,
    decimal ValorInventario,
    bool EstaBajoMinimo,
    int PorcentajeStock,
    string NivelStock
);