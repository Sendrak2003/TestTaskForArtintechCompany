namespace Test;

public class Item
{
    public string Name { get; }
    public int Weight { get; }

    public Item(string name, int weight)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));
        
        if (weight < 0)
            throw new ArgumentOutOfRangeException(nameof(weight), "Weight cannot be negative.");

        Name = name;
        Weight = weight;
    }
}
