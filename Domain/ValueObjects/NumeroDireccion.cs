using System;
using System.Text.RegularExpressions;

namespace Domain.ValueObjects;

public sealed class NumeroDireccion
    {
    public string Value { get; }

    // Constructor privado para asegurar inmutabilidad
    private NumeroDireccion(string value)
    {
        Value = value;
    }

    // Fábrica de creación con validación
    public static NumeroDireccion Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("El número de dirección no puede estar vacío.", nameof(value));

        var regex = new Regex(@"^[A-Za-z0-9\s\-\#\.]+$");
        if (!regex.IsMatch(value))
            throw new ArgumentException("El número de dirección contiene caracteres inválidos.", nameof(value));

        if (value.Length > 100)
            throw new ArgumentException("El número de dirección no puede superar los 100 caracteres.", nameof(value));

        return new NumeroDireccion(value.Trim());
    }
    public override bool Equals(object? obj)
    {
        if (obj is not NumeroDireccion other)
            return false;

        return Value.Equals(other.Value, StringComparison.OrdinalIgnoreCase);
    }

    public override int GetHashCode() => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    public override string ToString() => Value;
    
    public static implicit operator string(NumeroDireccion numero) => numero.Value;
}