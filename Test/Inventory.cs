using System.Collections.ObjectModel;

namespace Test;

public class Inventory
{
    private readonly List<Item> _items = new();
    private readonly object _lock = new();
    public const int MaxWeight = 100;

    /// <summary>
    /// Returns a snapshot of the current items in the inventory.
    /// Thread-safe.
    /// </summary>
    public IReadOnlyList<Item> Items
    {
        get
        {
            lock (_lock)
            {
                return new List<Item>(_items).AsReadOnly();
            }
        }
    }

    /// <summary>
    /// Gets the total weight of items in the inventory.
    /// Thread-safe.
    /// </summary>
    public int CurrentWeight
    {
        get
        {
            lock (_lock)
            {
                return _items.Sum(i => i.Weight);
            }
        }
    }

    public void AddItem(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);

        lock (_lock)
        {
            int currentTotalWeight = _items.Sum(i => i.Weight);
            
            if (currentTotalWeight + item.Weight > MaxWeight)
            {
                throw new InvalidOperationException($"Cannot add item '{item.Name}' (Weight: {item.Weight}). Max inventory weight is {MaxWeight}. Current weight: {currentTotalWeight}.");
            }

            var existingItem = _items.FirstOrDefault(i => i.Name == item.Name);
            if (existingItem != null)
            {
                int newWeight = existingItem.Weight + item.Weight;
                _items.Remove(existingItem);
                _items.Add(new Item(existingItem.Name, newWeight));
            }
            else
            {
                _items.Add(item);
            }
        }
    }

    public bool RemoveItem(Item item)
    {
        lock (_lock)
        {
            return _items.Remove(item);
        }
    }

    public IEnumerable<Item> Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
             return Enumerable.Empty<Item>();
        }

        lock (_lock)
        {
            return _items
                .Where(i => i.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
