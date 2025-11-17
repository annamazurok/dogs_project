using Api.Dtos;
using Api.Modules.Errors;
using Api.Services.Abstract;
using Application.Dogs.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[ApiController]
[Route("")]
[EnableRateLimiting("default")]
public class DogsController(
    IDogsControllerService service,
    ISender sender) : ControllerBase
{
    [HttpGet("dogs")]
    public async Task<ActionResult<IReadOnlyList<DogDto>>> GetDogs(
        [FromQuery] DogsQueryParameters query, 
        CancellationToken cancellationToken)
    {
        var result = await service.GetAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpPost("dog")]
    public async Task<ActionResult<DogDto>> CreateDog(
        [FromBody] CreateDogDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateDogCommand
        {
            Name = request.Name,
            Color = request.Color,
            TailLength = request.TailLength,
            Weight = request.Weight
        };
        
        var newDog = await sender.Send(input, cancellationToken);

        return newDog.Match<ActionResult<DogDto>>(
            d => DogDto.FromDomainModel(d),
            e => e.ToObjectResult());
    }
}
