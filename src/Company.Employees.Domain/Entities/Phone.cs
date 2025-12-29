using Company.Employees.Domain.ValueObjects;

namespace Company.Employees.Domain.Entities;

public class Phone
{
    public Guid Id { get; private set; }
    public Guid EmployeeId { get; private set; }
    public PhoneNumber Number { get; private set; } = null!;
    public Employee Employee { get; private set; } = null!;

    private Phone() { }

    public Phone(Guid id, Guid employeeId, PhoneNumber number)
    {
        Id = id;
        EmployeeId = employeeId;
        Number = number;
    }
}

