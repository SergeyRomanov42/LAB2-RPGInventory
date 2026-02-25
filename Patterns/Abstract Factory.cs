namespace RPGInventory.Patterns;

public interface IItemFactory
{
    Item CreateWeapon(string name, string description, int damage);
    Item CreateArmor(string name, string description, int protection);
    Item CreatePotion(string name, string description, int healAmount);
    Item CreateQuestItem(string name, string description, bool isCompleted); // НОВЫЙ МЕТОД
}

public class StandardFactory : IItemFactory
{
    public Item CreateWeapon(string name, string description, int damage) => 
        new Weapon(name, description, damage);
    public Item CreateArmor(string name, string description, int protection) => 
        new Armor(name, description, protection);
    public Item CreatePotion(string name, string description, int healAmount) => 
        new Potion(name, description, healAmount);
    public Item CreateQuestItem(string name, string description, bool isCompleted) => 
        new QuestItem(name, description, isCompleted);
}