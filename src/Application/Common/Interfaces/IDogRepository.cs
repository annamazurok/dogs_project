using Domain;

namespace Application.Common.Interfaces;

public interface IDogRepository
{
    Task<Dog> AddAsync(Dog entity, CancellationToken cancellationToken);
}