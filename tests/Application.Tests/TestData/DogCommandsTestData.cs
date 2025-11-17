using Application.Dogs.Commands;
using Domain;

namespace Application.Tests.TestData;

public static class DogTestData
{
    public static CreateDogCommand NewCreateDogCommand()
    {
        return new CreateDogCommand
        {
            Name = "Buddy",
            Color = "brown",
            TailLength = 10,
            Weight = 12
        };
    }

    public static Dog NewDog()
    {
        return Dog.New(Guid.NewGuid(), "Buddy", "brown", 10, 12);
    }
}