namespace RPGInventory.Patterns;

public class WeaponBuilder
{
    private string name = "Default Sword";
    private string description = "A basic sword";
    private int damage = 5;

    public WeaponBuilder SetName(string name) { this.name = name; return this; }
    public WeaponBuilder SetDescription(string description) { this.description = description; return this; }
    public WeaponBuilder SetDamage(int damage) { this.damage = damage; return this; }

    public Weapon Build() => 
        new Weapon(name, description, damage);
}

public class ArmorBuilder
{
    private string name = "Default Armor";
    private string description = "Basic armor";
    private int protection = 3;

    public ArmorBuilder SetName(string name) { this.name = name; return this; }
    public ArmorBuilder SetDescription(string description) { this.description = description; return this; }
    public ArmorBuilder SetProtection(int protection) { this.protection = protection; return this; }

    public Armor Build() => 
        new Armor(name, description, protection);
}

public class QuestItemBuilder
{
    private string name = "Default Quest Item";
    private string description = "A basic quest item";
    private bool isCompleted = false;

    public QuestItemBuilder SetName(string name) { this.name = name; return this; }
    public QuestItemBuilder SetDescription(string description) { this.description = description; return this; }
    public QuestItemBuilder SetCompleted(bool isCompleted) { this.isCompleted = isCompleted; return this; }

    public QuestItem Build() => 
        new QuestItem(name, description, isCompleted);
}