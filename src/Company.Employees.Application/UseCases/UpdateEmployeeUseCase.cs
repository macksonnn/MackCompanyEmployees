using Company.Employees.Application.DTOs;
using Company.Employees.Application.Interfaces;
using Company.Employees.Domain.ValueObjects;

namespace Company.Employees.Application.UseCases;

public class UpdateEmployeeUseCase
{
    private readonly IEmployeeRepository _employeeRepository;

    public UpdateEmployeeUseCase(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<EmployeeResponse> ExecuteAsync(
        Guid employeeId,
        UpdateEmployeeRequest request,
        CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(employeeId, cancellationToken);
        
        if (employee == null)
            throw new KeyNotFoundException("Employee not found.");

        // Verificar se email já existe em outro funcionário
        var existingEmail = await _employeeRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingEmail != null && existingEmail.Id != employeeId)
            throw new InvalidOperationException("Email already exists.");

        // Atualizar funcionário
        employee.Update(
            request.FirstName,
            request.LastName,
            request.Email,
            request.BirthDate,
            request.ManagerId);

        // Atualizar telefones
        employee.Phones.Clear();
        foreach (var phoneNumber in request.Phones)
        {
            var phone = new Domain.Entities.Phone(
                Guid.NewGuid(),
                employee.Id,
                PhoneNumber.Create(phoneNumber));
            employee.AddPhone(phone);
        }

        await _employeeRepository.UpdateAsync(employee, cancellationToken);

        return MapToResponse(employee);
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

