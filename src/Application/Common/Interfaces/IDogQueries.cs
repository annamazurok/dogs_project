using Domain;
using LanguageExt;

namespace Application.Common.Interfaces;

public interface IDogQueries
{
    Task<IReadOnlyList<Dog>> GetAllAsync(CancellationToken cancellationToken);
    Task<Option<Dog>> GetByNameAsync(string name, CancellationToken cancellationToken);
    Task<IReadOnlyList<Dog>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<Dog>> GetSortedAsync(string attribute, string order, CancellationToken cancellationToken);

    Task<IReadOnlyList<Dog>> GetSortedPagedAsync(string attribute, string order, int pageNumber, int pageSize,
        CancellationToken cancellationToken);
}