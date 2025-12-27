namespace Test;

internal class Program
{
    static void Main(string[] args)
    {
        var inventory = new Inventory();

        void PrintInventory(string title)
        {
            Console.WriteLine($"-- {title} --");
            Console.WriteLine($"Total weight: {inventory.CurrentWeight}/{Inventory.MaxWeight}");
            foreach (var it in inventory.Items)
            {
                Console.WriteLine($" - {it.Name} (Weight: {it.Weight})");
            }
            Console.WriteLine();
        }

        // Add some items
        inventory.AddItem(new Item("Sword", 10));
        inventory.AddItem(new Item("Shield", 15));
        inventory.AddItem(new Item("Potion", 2));
        PrintInventory("After adding Sword, Shield, Potion");

        // Adding another Potion merges weights by name
        inventory.AddItem(new Item("Potion", 3));
        PrintInventory("After adding another Potion (merged)");

        // Add duplicates by name to demonstrate merging
        inventory.AddItem(new Item("Coin", 1));
        inventory.AddItem(new Item("Coin", 2));
        inventory.AddItem(new Item("Coin", 3));
        PrintInventory("After adding duplicate Coins (merged)");

        // Demonstrate invalid Item construction
        try
        {
            var bad = new Item("", 1);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Invalid item name error: {ex.Message}");
        }

        try
        {
            var bad = new Item("Rock", -5);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Invalid item weight error: {ex.Message}");
        }
        Console.WriteLine();

        // Search items
        var search = inventory.Search("s");
        Console.WriteLine("Search results for 's':");
        foreach (var it in search)
            Console.WriteLine($" * {it.Name} (Weight: {it.Weight})");
        Console.WriteLine();

        // Attempt to add an overweight item (weight > MaxWeight)
        try
        {
            inventory.AddItem(new Item("Anvil", 101));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Expected error adding Anvil: {ex.Message}");
            Console.WriteLine();
        }

        // Remove an item (remove Potion by reference from snapshot)
        var potion = inventory.Items.FirstOrDefault(i => i.Name == "Potion");
        if (potion != null)
        {
            var removed = inventory.RemoveItem(potion);
            Console.WriteLine($"Removed Potion: {removed}");
        }
        PrintInventory("Final inventory");
    }
}
