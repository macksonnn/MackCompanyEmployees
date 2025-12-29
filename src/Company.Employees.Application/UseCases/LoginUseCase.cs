using Company.Employees.Application.DTOs;
using Company.Employees.Application.Interfaces;

namespace Company.Employees.Application.UseCases;

public class LoginUseCase
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginUseCase(
        IEmployeeRepository employeeRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _employeeRepository = employeeRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<LoginResponse> ExecuteAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByEmailAsync(request.Email, cancellationToken);
        
        if (employee == null)
            throw new UnauthorizedAccessException("Invalid email or password.");

        if (!_passwordHasher.VerifyPassword(request.Password, employee.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        var token = _jwtTokenService.GenerateToken(employee.Id, employee.RoleLevel);

        return new LoginResponse
        {
            Token = token,
            UserId = employee.Id,
            RoleLevel = employee.RoleLevel.ToString()
        };
    }
}

