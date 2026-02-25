using NUnit.Framework;
using RPGInventory;

namespace UnitTest;

[TestFixture]
public class PlayerTests
{
    [Test]
    public void Player_CreatesWithInventory()
    {
        var player = new Player();
        Assert.IsNotNull(player.Inventory);
    }

    [Test]
    public void Player_CanAddItemsToInventory()
    {
        var player = new Player();
        player.Inventory.AddItem(new Armor("Leather Armor", "Basic armor", 5));
        Assert.AreEqual(1, player.Inventory.GetItemsCount());
    }

    [Test]
    public void Player_EquipsWeapon()
    {
        var player = new Player();
        var weapon = new Weapon("Sword", "Basic sword", 10);
        player.Inventory.AddItem(weapon);
    
        var originalOut = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);

        player.Inventory.EquipItem(0);
        Assert.IsTrue(writer.ToString().Contains("Equipped Sword"));
    }
}