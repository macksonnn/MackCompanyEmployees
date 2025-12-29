using Company.Employees.Application.DTOs;
using Company.Employees.Application.Interfaces;
using Company.Employees.Domain.Entities;
using Company.Employees.Domain.Enums;
using Company.Employees.Domain.ValueObjects;

namespace Company.Employees.Application.UseCases;

public class CreateEmployeeUseCase
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IPasswordHasher _passwordHasher;

    public CreateEmployeeUseCase(
        IEmployeeRepository employeeRepository,
        IPasswordHasher passwordHasher)
    {
        _employeeRepository = employeeRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<EmployeeResponse> ExecuteAsync(
        CreateEmployeeRequest request,
        RoleLevel currentUserRole,
        CancellationToken cancellationToken = default)
    {
        // Validar hierarquia de permissões
        ValidateRoleHierarchy(currentUserRole, request.RoleLevel);

        // Verificar se documento já existe
        var existingEmployee = await _employeeRepository.GetByDocumentNumberAsync(
            request.DocumentNumber, 
            cancellationToken);
        
        if (existingEmployee != null)
            throw new InvalidOperationException("Document number already exists.");

        // Verificar se email já existe
        var existingEmail = await _employeeRepository.GetByEmailAsync(
            request.Email, 
            cancellationToken);
        
        if (existingEmail != null)
            throw new InvalidOperationException("Email already exists.");

        // Criar funcionário
        var documentNumber = DocumentNumber.Create(request.DocumentNumber);
        var passwordHash = _passwordHasher.HashPassword(request.Password);
        
        var employee = new Employee(
            Guid.NewGuid(),
            request.FirstName,
            request.LastName,
            request.Email,
            documentNumber,
            request.BirthDate,
            passwordHash,
            request.RoleLevel,
            request.ManagerId);

        // Adicionar telefones
        foreach (var phoneNumber in request.Phones)
        {
            var phone = new Phone(
                Guid.NewGuid(),
                employee.Id,
                PhoneNumber.Create(phoneNumber));
            employee.AddPhone(phone);
        }

        await _employeeRepository.CreateAsync(employee, cancellationToken);

        return MapToResponse(employee);
    }

    private static void ValidateRoleHierarchy(RoleLevel currentUserRole, RoleLevel targetRole)
    {
        if (currentUserRole == RoleLevel.Employee)
        {
            if (targetRole != RoleLevel.Employee)
                throw new UnauthorizedAccessException("Employee cannot create users with higher permissions.");
        }
        else if (currentUserRole == RoleLevel.Leader)
        {
            if (targetRole == RoleLevel.Director)
                throw new UnauthorizedAccessException("Leader cannot create Director.");
        }
        // Director pode criar qualquer nível abaixo
    }

    private static EmployeeResponse MapToResponse(Employee employee)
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

