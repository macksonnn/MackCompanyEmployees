namespace Company.Employees.Application.DTOs;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public string RoleLevel { get; set; } = string.Empty;
}

