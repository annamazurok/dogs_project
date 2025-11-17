using FluentValidation;

namespace Application.Dogs.Commands;

public class CreateDogCommandValidator : AbstractValidator<CreateDogCommand>
{
    public CreateDogCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(3).MaximumLength(255);
        RuleFor(x => x.Color).NotEmpty().MinimumLength(3).MaximumLength(255);
        RuleFor(x => x.TailLength).NotEmpty().GreaterThan(0);
        RuleFor(x => x.Weight).NotEmpty().GreaterThan(0);
    }
}