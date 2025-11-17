namespace Domain;

public class Dog
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Color { get; private set; }
    public float TailLength { get; private set; }
    public float Weight { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ModifiedAt { get; private set; }

    private Dog() { }
    private Dog(Guid id, string name, string color, float tailLength, float weight, DateTime createdAt, DateTime? modifiedAt)
        => (Id, Name, Color, TailLength, Weight, CreatedAt, ModifiedAt) 
            = (id, name, color, tailLength, weight, createdAt, modifiedAt);

    public static Dog New(Guid id, string name, string color, float tailLength, float weight)
    {
        return new Dog(id, name, color, tailLength, weight, DateTime.Now, null);
    }
}