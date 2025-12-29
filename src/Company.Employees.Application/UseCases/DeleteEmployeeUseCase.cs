using Company.Employees.Application.Interfaces;

namespace Company.Employees.Application.UseCases;

public class DeleteEmployeeUseCase
{
    private readonly IEmployeeRepository _employeeRepository;

    public DeleteEmployeeUseCase(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);
        
        if (employee == null)
            throw new KeyNotFoundException("Employee not found.");

        await _employeeRepository.DeleteAsync(id, cancellationToken);
    }
}

