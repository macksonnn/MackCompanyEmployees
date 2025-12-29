using Company.Employees.Application.DTOs;
using Company.Employees.Application.UseCases;
using Company.Employees.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Company.Employees.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly CreateEmployeeUseCase _createEmployeeUseCase;
    private readonly UpdateEmployeeUseCase _updateEmployeeUseCase;
    private readonly GetEmployeesUseCase _getEmployeesUseCase;
    private readonly DeleteEmployeeUseCase _deleteEmployeeUseCase;
    private readonly ILogger<EmployeesController> _logger;

    public EmployeesController(
        CreateEmployeeUseCase createEmployeeUseCase,
        UpdateEmployeeUseCase updateEmployeeUseCase,
        GetEmployeesUseCase getEmployeesUseCase,
        DeleteEmployeeUseCase deleteEmployeeUseCase,
        ILogger<EmployeesController> logger)
    {
        _createEmployeeUseCase = createEmployeeUseCase;
        _updateEmployeeUseCase = updateEmployeeUseCase;
        _getEmployeesUseCase = getEmployeesUseCase;
        _deleteEmployeeUseCase = deleteEmployeeUseCase;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeResponse>>> GetEmployees()
    {
        var employees = await _getEmployeesUseCase.ExecuteAsync();
        return Ok(employees);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeResponse>> GetEmployee(Guid id)
    {
        var employees = await _getEmployeesUseCase.ExecuteAsync();
        var employee = employees.FirstOrDefault(e => e.Id == id);
        
        if (employee == null)
            return NotFound(new { error = "Employee not found." });

        return Ok(employee);
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeResponse>> CreateEmployee([FromBody] CreateEmployeeRequest request)
    {
        try
        {
            var currentUserRole = GetCurrentUserRole();
            var employee = await _createEmployeeUseCase.ExecuteAsync(request, currentUserRole);
            _logger.LogInformation("Employee created: {EmployeeId}", employee.Id);
            return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, employee);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Unauthorized attempt to create employee. Reason: {Reason}", ex.Message);
            return Forbid(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Invalid operation: {Reason}", ex.Message);
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<EmployeeResponse>> UpdateEmployee(
        Guid id,
        [FromBody] UpdateEmployeeRequest request)
    {
        try
        {
            var employee = await _updateEmployeeUseCase.ExecuteAsync(id, request);
            _logger.LogInformation("Employee updated: {EmployeeId}", id);
            return Ok(employee);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "DirectorOnly")]
    public async Task<IActionResult> DeleteEmployee(Guid id)
    {
        try
        {
            await _deleteEmployeeUseCase.ExecuteAsync(id);
            _logger.LogInformation("Employee deleted: {EmployeeId}", id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    private RoleLevel GetCurrentUserRole()
    {
        var roleClaim = User.FindFirst("RoleLevel")?.Value;
        if (string.IsNullOrEmpty(roleClaim) || !Enum.TryParse<RoleLevel>(roleClaim, out var role))
        {
            throw new UnauthorizedAccessException("Invalid user role.");
        }
        return role;
    }
}

