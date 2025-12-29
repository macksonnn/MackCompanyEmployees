using Company.Employees.Domain.Enums;
using Company.Employees.Domain.ValueObjects;

namespace Company.Employees.Domain.Entities;

public class Employee
{
    public Guid Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public DocumentNumber DocumentNumber { get; private set; }
    public DateTime BirthDate { get; private set; }
    public string PasswordHash { get; private set; }
    public RoleLevel RoleLevel { get; private set; }
    public Guid? ManagerId { get; private set; }
    public Employee? Manager { get; private set; }
    public ICollection<Employee> Subordinates { get; private set; }
    public ICollection<Phone> Phones { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Employee()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        Email = string.Empty;
        DocumentNumber = null!;
        PasswordHash = string.Empty;
        Subordinates = new List<Employee>();
        Phones = new List<Phone>();
    }

    public Employee(
        Guid id,
        string firstName,
        string lastName,
        string email,
        DocumentNumber documentNumber,
        DateTime birthDate,
        string passwordHash,
        RoleLevel roleLevel,
        Guid? managerId = null)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        DocumentNumber = documentNumber;
        BirthDate = birthDate;
        PasswordHash = passwordHash;
        RoleLevel = roleLevel;
        ManagerId = managerId;
        Subordinates = new List<Employee>();
        Phones = new List<Phone>();
        CreatedAt = DateTime.UtcNow;

        Validate();
    }

    public void Update(
        string firstName,
        string lastName,
        string email,
        DateTime birthDate,
        Guid? managerId)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        BirthDate = birthDate;
        ManagerId = managerId;
        UpdatedAt = DateTime.UtcNow;

        Validate();
    }

    public void AddPhone(Phone phone)
    {
        if (phone == null)
            throw new ArgumentNullException(nameof(phone));

        Phones.Add(phone);
    }

    public void RemovePhone(Phone phone)
    {
        if (phone == null)
            throw new ArgumentNullException(nameof(phone));

        Phones.Remove(phone);
    }

    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(FirstName))
            throw new ArgumentException("First name is required.", nameof(FirstName));

        if (string.IsNullOrWhiteSpace(LastName))
            throw new ArgumentException("Last name is required.", nameof(LastName));

        if (string.IsNullOrWhiteSpace(Email))
            throw new ArgumentException("Email is required.", nameof(Email));

        if (!IsValidEmail(Email))
            throw new ArgumentException("Invalid email format.", nameof(Email));

        if (DocumentNumber == null)
            throw new ArgumentException("Document number is required.", nameof(DocumentNumber));

        var age = CalculateAge(BirthDate);
        if (age < 18)
            throw new InvalidOperationException("Employee must be at least 18 years old.");
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    private static int CalculateAge(DateTime birthDate)
    {
        var today = DateTime.Today;
        var age = today.Year - birthDate.Year;
        if (birthDate.Date > today.AddYears(-age)) age--;
        return age;
    }
}

