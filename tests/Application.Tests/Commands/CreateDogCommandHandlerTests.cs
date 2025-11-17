using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Dogs.Commands;
using Application.Tests.TestData;
using Domain;
using FluentAssertions;
using Moq;

namespace Application.Tests.Commands
{
    public class CreateDogCommandHandlerTests
    {
        [Fact]
        public async Task ShouldReturnDogAlreadyExistExceptionWhenDogExists()
        {
            var existingDog = DogTestData.NewDog();
            var mockRepo = new Mock<IDogRepository>();
            var mockQueries = new Mock<IDogQueries>();
            mockQueries.Setup(q => q.GetByNameAsync("Buddy", It.IsAny<CancellationToken>()))
                       .ReturnsAsync(existingDog);

            var handler = new CreateDogCommandHandler(mockRepo.Object, mockQueries.Object);
            var command = DogTestData.NewCreateDogCommand();

            var result = await handler.Handle(command, CancellationToken.None);

            result.IsLeft.Should().BeTrue();
            result.IfLeft(d => d.Should().BeOfType<DogAlreadyExistException>());
        }

        [Fact]
        public async Task ShouldReturnDogWhenCreateSucceeds()
        {
            var mockRepo = new Mock<IDogRepository>();
            var mockQueries = new Mock<IDogQueries>();
            mockQueries.Setup(q => q.GetByNameAsync("Buddy", It.IsAny<CancellationToken>()))
                       .ReturnsAsync(() => null);

            var dogToReturn = DogTestData.NewDog();
            mockRepo.Setup(r => r.AddAsync(It.IsAny<Dog>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(dogToReturn);

            var handler = new CreateDogCommandHandler(mockRepo.Object, mockQueries.Object);
            var command = DogTestData.NewCreateDogCommand();
            
            var result = await handler.Handle(command, CancellationToken.None);

            result.IsRight.Should().BeTrue();
            result.IfRight(d => d.Should().Be(dogToReturn));
        }

        [Fact]
        public async Task ShouldReturnUnhandledDogExceptionWhenRepositoryThrows()
        {
            var mockRepo = new Mock<IDogRepository>();
            var mockQueries = new Mock<IDogQueries>();
            mockQueries.Setup(q => q.GetByNameAsync("Buddy", It.IsAny<CancellationToken>()))
                       .ReturnsAsync(() => null);

            mockRepo.Setup(r => r.AddAsync(It.IsAny<Dog>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new Exception("DB error"));

            var handler = new CreateDogCommandHandler(mockRepo.Object, mockQueries.Object);
            var command = DogTestData.NewCreateDogCommand();

            var result = await handler.Handle(command, CancellationToken.None);

            result.IsLeft.Should().BeTrue();
            result.IfLeft(d => d.Should().BeOfType<UnhandledDogException>());
        }
    }
}
