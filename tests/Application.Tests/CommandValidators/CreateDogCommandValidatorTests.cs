using Application.Dogs.Commands;
using FluentAssertions;

namespace Application.Tests.CommandValidators
{
    public class CreateDogCommandValidatorTests
    {
        private readonly CreateDogCommandValidator _validator = new();

        [Fact]
        public void ShouldHaveErrorWhenNameIsEmpty()
        {
            var command = new CreateDogCommand
            {
                Name = "",
                Color = "White",
                TailLength = 5,
                Weight = 10
            };

            var result = _validator.Validate(command);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == "Name");
        }

        [Fact]
        public void ShouldHaveErrorWhenTailLengthOrWeightInvalid()
        {
            var command = new CreateDogCommand
            {
                Name = "Buddy",
                Color = "Brown",
                TailLength = 0,
                Weight = -1
            };

            var result = _validator.Validate(command);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == "TailLength");
            result.Errors.Should().Contain(e => e.PropertyName == "Weight");
        }

        [Fact]
        public void ShouldPassWhenAllFieldsValid()
        {
            var command = new CreateDogCommand
            {
                Name = "Buddy",
                Color = "Brown",
                TailLength = 10,
                Weight = 12
            };

            var result = _validator.Validate(command);

            result.IsValid.Should().BeTrue();
        }
    }
}
