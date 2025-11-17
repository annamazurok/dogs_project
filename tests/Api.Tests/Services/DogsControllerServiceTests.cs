using Api.Dtos;
using Api.Services.Implementation;
using Application.Common.Interfaces;
using Moq;
using Api.Tests.TestData;
using FluentAssertions;

namespace Api.Tests.Services;

public class DogsControllerServiceTests
{
    private readonly Mock<IDogQueries> _dogQueriesMock;
    private readonly DogsControllerService _service;

    public DogsControllerServiceTests()
    {
        _dogQueriesMock = new Mock<IDogQueries>();
        _service = new DogsControllerService(_dogQueriesMock.Object);
    }

    [Fact]
    public async Task GetAsyncShouldReturnAllWhenNoParamsProvided()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;

        _dogQueriesMock
            .Setup(x => x.GetAllAsync(cancellationToken))
            .ReturnsAsync(DogTestData.NewDogsList);

        var query = new DogsQueryParameters();

        // Act
        var result = await _service.GetAsync(query, cancellationToken);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(DogTestData.NewDogsList.Count);

        _dogQueriesMock.Verify(x => x.GetAllAsync(cancellationToken), Times.Once);
    }

    [Fact]
    public async Task GetAsyncShouldCallPagedWhenPagingProvided()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;

        _dogQueriesMock
            .Setup(x => x.GetPagedAsync(1, 10, cancellationToken))
            .ReturnsAsync(DogTestData.NewDogsList);

        var query = new DogsQueryParameters
        {
            PageNumber = 1,
            PageSize = 10
        };

        // Act
        var result = await _service.GetAsync(query, cancellationToken);

        // Assert
        result.Should().NotBeNull();

        _dogQueriesMock.Verify(
            x => x.GetPagedAsync(1, 10, cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task GetAsyncShouldCallSortedWhenSortingProvided()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;

        _dogQueriesMock
            .Setup(x => x.GetSortedAsync("name", "asc", cancellationToken))
            .ReturnsAsync(DogTestData.NewDogsList);

        var query = new DogsQueryParameters
        {
            Attribute = "name",
            Order = "asc"
        };

        // Act
        var result = await _service.GetAsync(query, cancellationToken);

        // Assert
        result.Should().NotBeNull();

        _dogQueriesMock.Verify(
            x => x.GetSortedAsync("name", "asc", cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task GetAsyncShouldCallSortedPagedWhenSortingAndPagingProvided()
    {
        // Arrange
        var cancellationToken = CancellationToken.None;

        _dogQueriesMock
            .Setup(x => x.GetSortedPagedAsync("age", "desc", 2, 5, cancellationToken))
            .ReturnsAsync(DogTestData.NewDogsList);

        var query = new DogsQueryParameters
        {
            Attribute = "age",
            Order = "desc",
            PageNumber = 2,
            PageSize = 5
        };

        // Act
        var result = await _service.GetAsync(query, cancellationToken);

        // Assert
        result.Should().NotBeNull();

        _dogQueriesMock.Verify(
            x => x.GetSortedPagedAsync("age", "desc", 2, 5, cancellationToken),
            Times.Once);
    }
}
