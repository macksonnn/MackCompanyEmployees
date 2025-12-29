using Company.Employees.Application.DTOs;
using Company.Employees.Application.Interfaces;

namespace Company.Employees.Application.UseCases;

public class GetEmployeesUseCase
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeesUseCase(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<IEnumerable<EmployeeResponse>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var employees = await _employeeRepository.GetAllAsync(cancellationToken);
        
        return employees.Select(MapToResponse);
    }

    private static EmployeeResponse MapToResponse(Domain.Entities.Employee employee)
    {
        return new EmployeeResponse
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            DocumentNumber = employee.DocumentNumber.Value,
            BirthDate = employee.BirthDate,
            RoleLevel = employee.RoleLevel,
            ManagerId = employee.ManagerId,
            ManagerName = employee.Manager != null 
                ? $"{employee.Manager.FirstName} {employee.Manager.LastName}" 
                : null,
            Phones = employee.Phones.Select(p => p.Number.Value).ToList(),
            CreatedAt = employee.CreatedAt,
            UpdatedAt = employee.UpdatedAt
        };
    }
}

