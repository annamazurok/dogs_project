using Application.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class DogErrorFactory
{
    public static ObjectResult ToObjectResult(this DogException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                DogAlreadyExistException => StatusCodes.Status409Conflict,
                UnhandledDogException => StatusCodes.Status500InternalServerError,
                DogNotFoundException => StatusCodes.Status404NotFound,
                _ => throw new NotImplementedException("Dog error handler does not implemented")
            }
        };
    }
}