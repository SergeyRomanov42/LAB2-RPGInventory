using NUnit.Framework;
using RPGInventory;

namespace UnitTest;

[TestFixture]
public class items_test
{
    [Test]
    public void Weapon_HasCorrectDamage()
    {
        var weapon = new Weapon("Sword", "Basic sword", 15);
        Assert.AreEqual(15, weapon.Damage);
    }

    [Test]
    public void Armor_HasCorrectProtection()
    {
        var armor = new Armor("Leather Armor", "Basic armor", 8);
        Assert.AreEqual(8, armor.Protection);
    }

    [Test]
    public void Potion_HealsCorrectAmount()
    {
        var potion = new Potion("Healing Potion", "Restores health", 25);
        Assert.AreEqual(25, potion.HealAmount);
    }

    [Test]
    public void QuestItem_InitializesCorrectly()
    {
        var quest = new QuestItem("Dragon's Key", "Key to the dragon's lair", false);
        Assert.IsFalse(quest.IsCompleted);
    }
}