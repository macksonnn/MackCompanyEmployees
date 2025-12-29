namespace Company.Employees.Domain.ValueObjects;

public sealed class DocumentNumber
{
    public string Value { get; private set; }

    private DocumentNumber(string value)
    {
        Value = value;
    }

    public static DocumentNumber Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Document number cannot be empty.", nameof(value));

        return new DocumentNumber(value.Trim());
    }

    public override bool Equals(object? obj)
    {
        return obj is DocumentNumber other && Value == other.Value;
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public override string ToString() => Value;
}

