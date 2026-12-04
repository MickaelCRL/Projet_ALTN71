using System.ComponentModel.DataAnnotations;
using RepairIT.Shared.Repairs;
using Shouldly;

namespace RepairIT.RepairService.Tests;

public class RepairValidationTests
{
    [Theory]
    [InlineData(0, true)]
    [InlineData(149.90, true)]
    [InlineData(-1, false)]
    [InlineData(100_001, false)]
    [InlineData(-0.4, false)]
    [InlineData(100_000.4, false)]
    [InlineData(1e20, false)]
    public void Validate_Amount_RejectOutOfRangeValues(decimal amount, bool expectedValid)
    {
        // Arrange
        var repair = new Repair { Type = RepairType.Diagnostic, Amount = amount };

        // Act
        var isValid = Validator.TryValidateObject(
            repair,
            new ValidationContext(repair),
            null,
            validateAllProperties: true
        );

        // Assert
        isValid.ShouldBe(expectedValid);
    }

    [Fact]
    public void Validate_UnknownType_ReturnInvalid()
    {
        // Arrange
        var repair = new Repair { Type = (RepairType)99 };

        // Act
        var isValid = Validator.TryValidateObject(
            repair,
            new ValidationContext(repair),
            null,
            validateAllProperties: true
        );

        // Assert
        isValid.ShouldBeFalse();
    }
}
