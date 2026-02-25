using NUnit.Framework;
using RPGInventory;
using RPGInventory.Patterns;

namespace UnitTest;

[TestFixture]
public class InventoryTests
{
    [Test]
    public void AddItem_AddsToInventory()
    {
        var inventory = new Inventory();
        inventory.AddItem(new Weapon("Sword", "Basic sword", 10));
        Assert.AreEqual(1, inventory.GetItemsCount());
    }

    [Test]
    public void UsePotion_HealsPlayer()
    {
        var inventory = new Inventory();
        var potion = new Potion("Healing Potion", "Restores health", 20);
        inventory.AddItem(potion);

        // Перехватываем вывод для проверки
        var originalOut = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);

        inventory.UseItem(0);
        Assert.IsTrue(writer.ToString().Contains("healed 20 HP"));
    }

    [Test]
    public void ImproveWeapon_WithEnchantStrategy()
    {
        var inventory = new Inventory();
        var weapon = new Weapon("Sword", "Basic sword", 10);
        inventory.AddItem(weapon);

        inventory.ImproveItem(0, new WeaponEnchantStrategy());
        Assert.AreEqual(20, weapon.Damage);
    }

    [Test]
    public void ActivateQuestState_MarksAsCompleted()
    {
        var inventory = new Inventory();
        var quest = new QuestItem("Dragon's Key", "Key to the dragon's lair", false);
        inventory.AddItem(quest);

        inventory.ActivateQuestState(0, true);
        Assert.IsTrue(quest.IsCompleted);
    }
}