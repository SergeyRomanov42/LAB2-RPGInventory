namespace RPGInventory.Patterns;

public interface IImprovementStrategy
{
    void Improve(Item item);
}

public class WeaponEnchantStrategy : IImprovementStrategy
{
    public void Improve(Item item){
        Console.WriteLine($"Weapon '{weapon.Name}' enchanted! Damage: {weapon.Damage}");
    }

}

public class ArmorUpgradeStrategy : IImprovementStrategy
{
    public void Improve(Item item){
        armor.Protection += 7;
        Console.WriteLine($"Armor '{armor.Name}' upgraded! Protection: {armor.Protection}");
    }
}

public class PotionEnhanceStrategy : IImprovementStrategy
{
    public void Improve(Item item){
         potion.HealAmount += 15;
        Console.WriteLine($"Potion '{potion.Name}' enhanced! Heal: {potion.HealAmount}");
    }
}

public class QuestCompleteStrategy : IImprovementStrategy
{
    public void Improve(Item item){
        questItem.IsCompleted = true;
        Console.WriteLine($"Quest item '{questItem.Name}' marked as completed!");

    }
}