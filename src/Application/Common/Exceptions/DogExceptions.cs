namespace Application.Common.Exceptions;

public abstract class DogException(Guid dogId,  string message, Exception? innerException = null)
: Exception(message, innerException)
{
    public Guid DogId => dogId;
}

public class DogAlreadyExistException(Guid dogId) : DogException(dogId, "Dog already exist exception");

public class DogNotFoundException(Guid dogId) : DogException(dogId, $"Dog not found under id {dogId}");

public class UnhandledDogException(Guid dogId, Exception? innerException = null) :  DogException(dogId, "Unhandled dog exception", innerException);