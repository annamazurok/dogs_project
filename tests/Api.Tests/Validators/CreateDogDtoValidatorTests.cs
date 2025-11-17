using Api.Dtos;
using Api.Modules.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace Api.Tests.Validators;

public class CreateDogDtoValidatorTests
{
    private readonly CreateDogDtoValidator _validator = new();

    [Fact]
    public void ShouldPassWhenModelIsValid()
    {
        // Arrange
        var dto = new CreateDogDto(
            Name: "Buddy",
            Color: "Brown",
            TailLength: 10,
            Weight: 20);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void ShouldFailWhenNameIsEmpty()
    {
        // Arrange
        var dto = new CreateDogDto("", "Black", 5, 10);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void ShouldFailWhenColorIsTooShort()
    {
        // Arrange
        var dto = new CreateDogDto("Doggo", "ab", 5, 10);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Color);
    }

    [Fact]
    public void ShouldFailWhenTailLengthIsZeroOrNegative()
    {
        // Arrange
        var dto1 = new CreateDogDto("Dog", "White", 0, 10);
        var dto2 = new CreateDogDto("Dog", "White", -2, 10);

        // Assert
        _validator.TestValidate(dto1).ShouldHaveValidationErrorFor(x => x.TailLength);
        _validator.TestValidate(dto2).ShouldHaveValidationErrorFor(x => x.TailLength);
    }

    [Fact]
    public void ShouldFailWhenWeightIsZeroOrNegative()
    {
        // Arrange
        var dto1 = new CreateDogDto("Dog", "White", 5, 0);
        var dto2 = new CreateDogDto("Dog", "White", 5, -10);

        // Assert
        _validator.TestValidate(dto1).ShouldHaveValidationErrorFor(x => x.Weight);
        _validator.TestValidate(dto2).ShouldHaveValidationErrorFor(x => x.Weight);
    }
}