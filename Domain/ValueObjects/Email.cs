using System;

namespace Domain.ValueObjects;

public class Email
    {
        public string Value { get; private set; }
        public Email(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El email no puede estar vacío.", nameof(value));

            if (!value.Contains("@") || !value.Contains("."))
                throw new ArgumentException("El formato del email no es válido.", nameof(value));

            Value = value.Trim();
        }

        public override string ToString() => Value;

    public static implicit operator Email(string v)
    {
        throw new NotImplementedException();
    }
}
