using Domain;

namespace Api.Dtos;

public record DogDto(
    Guid Id, 
    string Name, 
    string Color, 
    float TailLength, 
    float Weight, 
    DateTime CreatedAt, 
    DateTime? ModifiedAt)
{
    public static DogDto FromDomainModel(Dog model)
        => new(
            model.Id,
            model.Name,
            model.Color,
            model.TailLength,
            model.Weight,
            model.CreatedAt,
            model.ModifiedAt);
}

public record CreateDogDto(string Name, string Color, float TailLength, float Weight);

public record DogsQueryParameters
{
    public string? Attribute { get; set; }
    public string? Order { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
}