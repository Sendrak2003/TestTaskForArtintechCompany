using Xunit;
using Test;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Test.Tests;

public class InventoryTests
{
    [Fact]
    public void AddItem_ShouldAddItem_WhenWithinWeightLimit()
    {
        var inventory = new Inventory();
        var item = new Item("Sword", 10);

        inventory.AddItem(item);

        Assert.Single(inventory.Items);
        Assert.Equal(10, inventory.CurrentWeight);
        Assert.Equal("Sword", inventory.Items[0].Name);
    }

    [Fact]
    public void AddItem_ShouldThrow_WhenExceedsMaxWeight()
    {
        var inventory = new Inventory();
        inventory.AddItem(new Item("Heavy Armor", 90));

        var exception = Assert.Throws<InvalidOperationException>(() => 
            inventory.AddItem(new Item("Sword", 20)));
            
        Assert.Contains("Max inventory weight", exception.Message);
        Assert.Equal(90, inventory.CurrentWeight);
    }

    [Fact]
    public void AddItem_ShouldMergeDuplicates_WhenNameIsSame()
    {
        var inventory = new Inventory();
        inventory.AddItem(new Item("Potion", 10));
        inventory.AddItem(new Item("Potion", 20));

        Assert.Single(inventory.Items);
        Assert.Equal(30, inventory.CurrentWeight);
        Assert.Equal(30, inventory.Items[0].Weight);
    }

    [Fact]
    public void AddItem_ShouldMergeDuplicates_CheckMaxWeightBeforeMerge()
    {
        var inventory = new Inventory();
        inventory.AddItem(new Item("Gold", 80));
        Assert.Throws<InvalidOperationException>(() => 
            inventory.AddItem(new Item("Gold", 30)));
        
        Assert.Equal(80, inventory.CurrentWeight);
    }

    [Fact]
    public void Search_ShouldReturnMatchingItems()
    {
        var inventory = new Inventory();
        inventory.AddItem(new Item("Iron Sword", 10));
        inventory.AddItem(new Item("Steel Sword", 15));
        inventory.AddItem(new Item("Wooden Shield", 5));

        var results = inventory.Search("Sword").ToList();

        Assert.Equal(2, results.Count);
        Assert.Contains(results, i => i.Name == "Iron Sword");
        Assert.Contains(results, i => i.Name == "Steel Sword");
    }

    [Fact]
    public void Search_ShouldBeCaseInsensitive()
    {
        var inventory = new Inventory();
        inventory.AddItem(new Item("Apple", 1));

        var results = inventory.Search("apple").ToList();

        Assert.Single(results);
        Assert.Equal("Apple", results[0].Name);
    }

    [Fact]
    public void ThreadSafety_AddItem_ShouldBeThreadSafe()
    {
        var inventory = new Inventory();
        
        Parallel.For(0, 100, i =>
        {
            inventory.AddItem(new Item("Coin", 1));
        });

        Assert.Single(inventory.Items);
        Assert.Equal("Coin", inventory.Items[0].Name);
        Assert.Equal(100, inventory.Items[0].Weight);
        Assert.Equal(100, inventory.CurrentWeight);
    }
    
    [Fact]
    public void ThreadSafety_MixedOperations()
    {
        var inventory = new Inventory();
        
        Parallel.For(0, 100, i =>
        {
            inventory.AddItem(new Item($"Item{i}", 1));
        });
        
        Assert.Equal(100, inventory.Items.Count);
        Assert.Equal(100, inventory.CurrentWeight);
    }
}
