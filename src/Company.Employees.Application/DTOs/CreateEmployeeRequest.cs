using Company.Employees.Domain.Enums;

namespace Company.Employees.Application.DTOs;

public class CreateEmployeeRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DocumentNumber { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string Password { get; set; } = string.Empty;
    public RoleLevel RoleLevel { get; set; }
    public Guid? ManagerId { get; set; }
    public List<string> Phones { get; set; } = new();
}

