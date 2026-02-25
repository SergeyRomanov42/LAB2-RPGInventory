namespace RPGInventory;

public abstract class Item
{
    public string Name { get; set; }
    public string Description { get; set; }

    public Item(string name, string description)
    {
        Name = name;
        Description = description;
    }
}

public interface IUsable
{
    void Use();
}

public interface IEquipable
{
    void Equip();
}

public class Weapon : Item, IEquipable
{
    public int Damage { get; set; }

    public Weapon(string name, string description, int damage) 
        : base(name, description)
    {
        Damage = damage;
    }

    public void Equip() => 
        Console.WriteLine($"Equipped {Name} with {Damage} damage.");
}

public class Armor : Item, IEquipable
{
    public int Protection { get; set; }

    public Armor(string name, string description, int protection) 
        : base(name, description)
    {
        Protection = protection;
    }

    public void Equip() => 
        Console.WriteLine($"Equipped {Name} with {Protection} protection.");
}

public class Potion : Item, IUsable
{
    public int HealAmount { get; set; }

    public Potion(string name, string description, int healAmount) 
        : base(name, description)
    {
        HealAmount = healAmount;
    }

    public void Use() => 
        Console.WriteLine($"Used {Name}, healed {HealAmount} HP.");
}

public class QuestItem : Item
{
    public bool IsCompleted { get; set; }

    public QuestItem(string name, string description, bool isCompleted) 
        : base(name, description)
    {
        IsCompleted = isCompleted;
    }
}