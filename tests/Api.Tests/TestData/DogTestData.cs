using Domain;

namespace Api.Tests.TestData;

public static class DogTestData
{
    public static List<Dog> NewDogsList =>
    [
        Dog.New(Guid.NewGuid(), "Neo", "red & amber", 22, 32),
        Dog.New(Guid.NewGuid(), "Jessy", "black & white", 7, 14)
    ];
}