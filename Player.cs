namespace RPGInventory;

public class Player
{
    public Inventory Inventory { get; set; }
    public string Name { get; }

    public Player()
    {
        Inventory = new Inventory();
    }
}