using Company.Employees.Application.DTOs;
using Company.Employees.Application.Interfaces;
using Company.Employees.Application.UseCases;
using Company.Employees.Domain.Entities;
using Company.Employees.Domain.Enums;
using Company.Employees.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace Company.Employees.Tests.Application;

public class CreateEmployeeUseCaseTests
{
    private readonly Mock<IEmployeeRepository> _repositoryMock;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly CreateEmployeeUseCase _useCase;

    public CreateEmployeeUseCaseTests()
    {
        _repositoryMock = new Mock<IEmployeeRepository>();
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _useCase = new CreateEmployeeUseCase(_repositoryMock.Object, _passwordHasherMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_EmployeeTryingToCreateLeader_ShouldThrowUnauthorizedException()
    {
        // Arrange
        var request = new CreateEmployeeRequest
        {
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane.doe@example.com",
            DocumentNumber = "98765432100",
            BirthDate = DateTime.UtcNow.AddYears(-25),
            Password = "password123",
            RoleLevel = RoleLevel.Leader
        };

        _repositoryMock.Setup(r => r.GetByDocumentNumberAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);
        _repositoryMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);

        // Act
        var act = async () => await _useCase.ExecuteAsync(request, RoleLevel.Employee);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Employee cannot create users with higher permissions.");
    }

    [Fact]
    public async Task ExecuteAsync_LeaderTryingToCreateDirector_ShouldThrowUnauthorizedException()
    {
        // Arrange
        var request = new CreateEmployeeRequest
        {
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane.doe@example.com",
            DocumentNumber = "98765432100",
            BirthDate = DateTime.UtcNow.AddYears(-25),
            Password = "password123",
            RoleLevel = RoleLevel.Director
        };

        _repositoryMock.Setup(r => r.GetByDocumentNumberAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);
        _repositoryMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);

        // Act
        var act = async () => await _useCase.ExecuteAsync(request, RoleLevel.Leader);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Leader cannot create Director.");
    }

    [Fact]
    public async Task ExecuteAsync_DuplicateDocumentNumber_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var request = new CreateEmployeeRequest
        {
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane.doe@example.com",
            DocumentNumber = "98765432100",
            BirthDate = DateTime.UtcNow.AddYears(-25),
            Password = "password123",
            RoleLevel = RoleLevel.Employee
        };

        var existingEmployee = new Employee(
            Guid.NewGuid(),
            "Existing",
            "Employee",
            "existing@example.com",
            DocumentNumber.Create("98765432100"),
            DateTime.UtcNow.AddYears(-30),
            "hash",
            RoleLevel.Employee);

        _repositoryMock.Setup(r => r.GetByDocumentNumberAsync("98765432100", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingEmployee);

        // Act
        var act = async () => await _useCase.ExecuteAsync(request, RoleLevel.Director);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Document number already exists.");
    }

    [Fact]
    public async Task ExecuteAsync_DirectorCreatingEmployee_ShouldCreateSuccessfully()
    {
        // Arrange
        var request = new CreateEmployeeRequest
        {
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane.doe@example.com",
            DocumentNumber = "98765432100",
            BirthDate = DateTime.UtcNow.AddYears(-25),
            Password = "password123",
            RoleLevel = RoleLevel.Employee,
            Phones = new List<string> { "11999999999" }
        };

        _repositoryMock.Setup(r => r.GetByDocumentNumberAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);
        _repositoryMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);
        _passwordHasherMock.Setup(h => h.HashPassword("password123"))
            .Returns("hashed_password");

        Employee? savedEmployee = null;
        _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
            .Callback<Employee, CancellationToken>((emp, ct) => savedEmployee = emp)
            .ReturnsAsync((Employee emp, CancellationToken ct) => emp);

        // Act
        var result = await _useCase.ExecuteAsync(request, RoleLevel.Director);

        // Assert
        result.Should().NotBeNull();
        result.FirstName.Should().Be("Jane");
        result.LastName.Should().Be("Doe");
        result.Email.Should().Be("jane.doe@example.com");
        result.RoleLevel.Should().Be(RoleLevel.Employee);
        result.Phones.Should().HaveCount(1);
        savedEmployee.Should().NotBeNull();
        savedEmployee!.Phones.Should().HaveCount(1);
    }
}

