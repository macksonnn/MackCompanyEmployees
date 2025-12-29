namespace Company.Employees.Application.DTOs;

public class UpdateEmployeeRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public Guid? ManagerId { get; set; }
    public List<string> Phones { get; set; } = new();
}

