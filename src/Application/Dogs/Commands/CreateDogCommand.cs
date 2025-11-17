using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain;
using LanguageExt;
using MediatR;

namespace Application.Dogs.Commands;

public class CreateDogCommand : IRequest<Either<DogException, Dog>>
{
    public required string Name { get; init; }
    public required string Color { get; init; }
    public required float TailLength { get; init; }
    public required float Weight { get; init; }
}

public class CreateDogCommandHandler(IDogRepository repository,
    IDogQueries dogQueries) 
    : IRequestHandler<CreateDogCommand, Either<DogException, Dog>>
{
    public async Task<Either<DogException, Dog>> Handle(CreateDogCommand request, CancellationToken cancellationToken)
    {
        var existingDog = await dogQueries.GetByNameAsync(request.Name, cancellationToken);

        return await existingDog.MatchAsync(
            d => new DogAlreadyExistException(d.Id),
            () => CreateAsync(request, cancellationToken));
    }

    private async Task<Either<DogException, Dog>> CreateAsync(CreateDogCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var dog = await repository.AddAsync(
                Dog.New(Guid.NewGuid(), request.Name, request.Color, 
                    request.TailLength, request.Weight), cancellationToken);
            return dog;
        }
        catch (Exception ex)
        {
            return new UnhandledDogException(Guid.Empty, ex);
        }
    }
}