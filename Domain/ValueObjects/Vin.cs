using System;
using System.Text.RegularExpressions;

namespace Domain.ValueObjects;

public sealed class Vin
    {
        public string Value { get; }

        public Vin(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El VIN no puede estar vacío.", nameof(value));

            
            if (value.Length != 17)
                throw new ArgumentException("El VIN debe tener exactamente 17 caracteres.", nameof(value));


            var regex = new Regex("^[A-HJ-NPR-Z0-9]{17}$", RegexOptions.IgnoreCase);
            if (!regex.IsMatch(value))
                throw new ArgumentException("El VIN contiene caracteres inválidos.", nameof(value));

            Value = value.ToUpperInvariant();
        }

        private Vin(string value, bool skipValidation)
        {
            Value = value;
        }

        public static Vin Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El VIN no puede estar vacío.", nameof(value));

            
            if (value.Length != 17)
                throw new ArgumentException("El VIN debe tener exactamente 17 caracteres.", nameof(value));


            var regex = new Regex("^[A-HJ-NPR-Z0-9]{17}$", RegexOptions.IgnoreCase);
            if (!regex.IsMatch(value))
                throw new ArgumentException("El VIN contiene caracteres inválidos.", nameof(value));

            return new Vin(value.ToUpperInvariant());
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Vin other)
                return false;

            return Value.Equals(other.Value, StringComparison.OrdinalIgnoreCase);
        }

        public override int GetHashCode() => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

        public override string ToString() => Value;

        public static implicit operator string(Vin vin) => vin.Value;
    }
