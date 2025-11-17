using Api.Dtos;
using Api.Services.Abstract;
using Application.Common.Interfaces;

namespace Api.Services.Implementation;

public class DogsControllerService(IDogQueries dogQueries) : IDogsControllerService
{
    public async Task<IReadOnlyList<DogDto>> GetAsync(
        DogsQueryParameters query,
        CancellationToken cancellationToken)
    {
        var hasSorting = !string.IsNullOrWhiteSpace(query.Attribute) &&
                         !string.IsNullOrWhiteSpace(query.Order);

        var hasPaging = query.PageNumber.HasValue &&
                        query.PageSize.HasValue;

        if (hasSorting && hasPaging)
        {
            var result = await dogQueries.GetSortedPagedAsync(
                query.Attribute!,
                query.Order!,
                query.PageNumber!.Value,
                query.PageSize!.Value,
                cancellationToken);

            return result.Select(DogDto.FromDomainModel).ToList();
        }

        if (hasSorting)
        {
            var result = await dogQueries.GetSortedAsync(
                query.Attribute!,
                query.Order!,
                cancellationToken);

            return result.Select(DogDto.FromDomainModel).ToList();
        }

        if (hasPaging)
        {
            var result = await dogQueries.GetPagedAsync(
                query.PageNumber!.Value,
                query.PageSize!.Value,
                cancellationToken);

            return result.Select(DogDto.FromDomainModel).ToList();
        }

        var all = await dogQueries.GetAllAsync(cancellationToken);
        return all.Select(DogDto.FromDomainModel).ToList();
    }
}