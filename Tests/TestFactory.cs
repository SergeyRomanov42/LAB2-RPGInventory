using NUnit.Framework;
using RPGInventory;
using RPGInventory.Patterns;

namespace UnitTest;

[TestFixture]
public class factory_tests
{
    [Test]
    public void StandardFactory_CreatesBasicItems()
    {
        var factory = new StandardFactory();
        var weapon = factory.CreateWeapon("Sword", "Basic sword", 10);
        Assert.AreEqual(10, ((Weapon)weapon).Damage);
    }

    [Test]
    public void MagicFactory_EnhancesItems()
    {
        var factory = new MagicFactory();
        var weapon = factory.CreateWeapon("Magic Sword", "Enchanted sword", 10);
        Assert.AreEqual(20, ((Weapon)weapon).Damage); // Удвоенный урон
    }

    [Test]
    public void MagicFactory_CreatesMagicQuestItems()
    {
        var factory = new MagicFactory();
        var quest = factory.CreateQuestItem("Magic Key", "Enchanted key", false);
        Assert.IsTrue(quest.Name.Contains("MAGIC"));
    }
}