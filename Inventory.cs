namespace RPGInventory;

public class Inventory
{
    private List<Item> items = new List<Item>();

    public void AddItem(Item item) => items.Add(item);
    public void RemoveItem(Item item) => items.Remove(item);

    public void DisplayInventory()
    {
        Console.WriteLine("Inventory:");
        foreach (var item in items)
        {
            Console.WriteLine($"- {item.Name}: {item.Description}");
        }
    }
}