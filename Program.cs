namespace RPGInventory;

class Program
{
    static void Main(string[] args)
    {
        Player player = new Player();

        var weapon = new Patterns.WeaponBuilder()
            .SetName("Sword")
            .SetDescription("A sharp sword")
            .SetDamage(10)
            .Build();

        var armor = new Patterns.ArmorBuilder()
            .SetName("Steel Armor")
            .SetDescription("Heavy steel armor")
            .SetProtection(15)
            .Build();

        var potion = new Potion("Healing Potion", "Restores health", 20);
        var questItem = new QuestItem("Key", "A key to the castle", false);

        player.Inventory.AddItem(weapon);
        player.Inventory.AddItem(armor);
        player.Inventory.AddItem(potion);
        player.Inventory.AddItem(questItem);

        player.Inventory.DisplayInventory();

        Console.WriteLine("\nUsing potion (index 2):");
        player.Inventory.UseItem(2);

        Console.WriteLine("\nEquipping weapon (index 0):");
        player.Inventory.EquipItem(0);

        Console.WriteLine("\nImproving weapon with enchant strategy:");
        player.Inventory.ImproveItem(0, new Patterns.WeaponEnchantStrategy());
    }
}