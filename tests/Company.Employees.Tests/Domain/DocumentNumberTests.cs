using Company.Employees.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace Company.Employees.Tests.Domain;

public class DocumentNumberTests
{
    [Fact]
    public void Create_WithValidValue_ShouldCreateSuccessfully()
    {
        // Act
        var documentNumber = DocumentNumber.Create("12345678900");

        // Assert
        documentNumber.Value.Should().Be("12345678900");
    }

    [Fact]
    public void Create_WithEmptyValue_ShouldThrowException()
    {
        // Act & Assert
        var act = () => DocumentNumber.Create("");

        act.Should().Throw<ArgumentException>()
            .WithMessage("Document number cannot be empty.*");
    }

    [Fact]
    public void Create_WithWhitespace_ShouldTrim()
    {
        // Act
        var documentNumber = DocumentNumber.Create("  12345678900  ");

        // Assert
        documentNumber.Value.Should().Be("12345678900");
    }

    [Fact]
    public void Equals_WithSameValue_ShouldReturnTrue()
    {
        // Arrange
        var doc1 = DocumentNumber.Create("12345678900");
        var doc2 = DocumentNumber.Create("12345678900");

        // Act & Assert
        doc1.Equals(doc2).Should().BeTrue();
    }
}

