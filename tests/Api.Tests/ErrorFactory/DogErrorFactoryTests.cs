using Api.Modules.Errors;
using Application.Common.Exceptions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Tests.ErrorFactory;

public class DogErrorFactoryTests
{
    [Fact]
    public void ToObjectResultShouldReturn409ForDogAlreadyExistException()
    {
        // Arrange
        var dogId = Guid.NewGuid();
        var exception = new DogAlreadyExistException(dogId);

        // Act
        var result = exception.ToObjectResult();

        // Assert
        result.Should().BeOfType<ObjectResult>();
        result.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        result.Value.Should().Be("Dog already exist exception");
    }

    [Fact]
    public void ToObjectResultShouldReturn404ForDogNotFoundException()
    {
        // Arrange
        var dogId = Guid.NewGuid();
        var exception = new DogNotFoundException(dogId);

        // Act
        var result = exception.ToObjectResult();

        // Assert
        result.Should().BeOfType<ObjectResult>();
        result.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        result.Value.Should().Be($"Dog not found under id {dogId}");
    }

    [Fact]
    public void ToObjectResultShouldReturn500ForUnhandledDogException()
    {
        // Arrange
        var dogId = Guid.NewGuid();
        var inner = new Exception("Inner error");
        var exception = new UnhandledDogException(dogId, inner);

        // Act
        var result = exception.ToObjectResult();

        // Assert
        result.Should().BeOfType<ObjectResult>();
        result.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        result.Value.Should().Be("Unhandled dog exception");
    }
}