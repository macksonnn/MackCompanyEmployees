using Company.Employees.Domain.Entities;
using Company.Employees.Domain.Enums;
using Company.Employees.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace Company.Employees.Tests.Domain;

public class EmployeeTests
{
    [Fact]
    public void CreateEmployee_WithValidData_ShouldCreateSuccessfully()
    {
        // Arrange
        var id = Guid.NewGuid();
        var birthDate = DateTime.UtcNow.AddYears(-25);
        var documentNumber = DocumentNumber.Create("12345678900");
        var passwordHash = "hashed_password";

        // Act
        var employee = new Employee(
            id,
            "John",
            "Doe",
            "john.doe@example.com",
            documentNumber,
            birthDate,
            passwordHash,
            RoleLevel.Employee);

        // Assert
        employee.Id.Should().Be(id);
        employee.FirstName.Should().Be("John");
        employee.LastName.Should().Be("Doe");
        employee.Email.Should().Be("john.doe@example.com");
        employee.DocumentNumber.Value.Should().Be("12345678900");
        employee.RoleLevel.Should().Be(RoleLevel.Employee);
    }

    [Fact]
    public void CreateEmployee_Under18YearsOld_ShouldThrowException()
    {
        // Arrange
        var id = Guid.NewGuid();
        var birthDate = DateTime.UtcNow.AddYears(-17);
        var documentNumber = DocumentNumber.Create("12345678900");
        var passwordHash = "hashed_password";

        // Act & Assert
        var act = () => new Employee(
            id,
            "John",
            "Doe",
            "john.doe@example.com",
            documentNumber,
            birthDate,
            passwordHash,
            RoleLevel.Employee);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Employee must be at least 18 years old.");
    }

    [Fact]
    public void CreateEmployee_WithEmptyFirstName_ShouldThrowException()
    {
        // Arrange
        var id = Guid.NewGuid();
        var birthDate = DateTime.UtcNow.AddYears(-25);
        var documentNumber = DocumentNumber.Create("12345678900");
        var passwordHash = "hashed_password";

        // Act & Assert
        var act = () => new Employee(
            id,
            "",
            "Doe",
            "john.doe@example.com",
            documentNumber,
            birthDate,
            passwordHash,
            RoleLevel.Employee);

        act.Should().Throw<ArgumentException>()
            .WithMessage("First name is required.*");
    }

    [Fact]
    public void CreateEmployee_WithInvalidEmail_ShouldThrowException()
    {
        // Arrange
        var id = Guid.NewGuid();
        var birthDate = DateTime.UtcNow.AddYears(-25);
        var documentNumber = DocumentNumber.Create("12345678900");
        var passwordHash = "hashed_password";

        // Act & Assert
        var act = () => new Employee(
            id,
            "John",
            "Doe",
            "invalid-email",
            documentNumber,
            birthDate,
            passwordHash,
            RoleLevel.Employee);

        act.Should().Throw<ArgumentException>()
            .WithMessage("Invalid email format.*");
    }

    [Fact]
    public void AddPhone_ShouldAddPhoneSuccessfully()
    {
        // Arrange
        var employee = CreateValidEmployee();
        var phone = new Phone(Guid.NewGuid(), employee.Id, PhoneNumber.Create("11999999999"));

        // Act
        employee.AddPhone(phone);

        // Assert
        employee.Phones.Should().Contain(phone);
        employee.Phones.Count.Should().Be(1);
    }

    [Fact]
    public void RemovePhone_ShouldRemovePhoneSuccessfully()
    {
        // Arrange
        var employee = CreateValidEmployee();
        var phone = new Phone(Guid.NewGuid(), employee.Id, PhoneNumber.Create("11999999999"));
        employee.AddPhone(phone);

        // Act
        employee.RemovePhone(phone);

        // Assert
        employee.Phones.Should().NotContain(phone);
        employee.Phones.Count.Should().Be(0);
    }

    private static Employee CreateValidEmployee()
    {
        var id = Guid.NewGuid();
        var birthDate = DateTime.UtcNow.AddYears(-25);
        var documentNumber = DocumentNumber.Create("12345678900");
        var passwordHash = "hashed_password";

        return new Employee(
            id,
            "John",
            "Doe",
            "john.doe@example.com",
            documentNumber,
            birthDate,
            passwordHash,
            RoleLevel.Employee);
    }
}

