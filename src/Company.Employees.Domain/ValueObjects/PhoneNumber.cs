namespace Company.Employees.Domain.ValueObjects;

public sealed class PhoneNumber
{
    public string Value { get; private set; }

    private PhoneNumber(string value)
    {
        Value = value;
    }

    public static PhoneNumber Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Phone number cannot be empty.", nameof(value));

        return new PhoneNumber(value.Trim());
    }

    public override bool Equals(object? obj)
    {
        return obj is PhoneNumber other && Value == other.Value;
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public override string ToString() => Value;
}

