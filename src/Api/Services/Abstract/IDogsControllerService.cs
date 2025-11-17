using Api.Dtos;
using LanguageExt;

namespace Api.Services.Abstract;

public interface IDogsControllerService
{
    Task<IReadOnlyList<DogDto>> GetAsync(
        DogsQueryParameters query,
        CancellationToken cancellationToken);
}