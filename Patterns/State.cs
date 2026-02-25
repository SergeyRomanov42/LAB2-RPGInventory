namespace RPGInventory.Patterns;

public interface IItemState
{
    void Activate(Item item);
}

public class DefaultState : IItemState
{
    public void Activate(Item item) => 
        Console.WriteLine($"{item.Name} is in default state");
}

public class EnhancedState : IItemState
{
    public void Activate(Item item) => 
        Console.WriteLine($"{item.Name} is ENHANCED!");
}

public class ItemStateManager
{
    private IItemState currentState = new DefaultState();

    public void SetState(IItemState newState) => 
        currentState = newState;

    public void Activate(Item item) => 
        currentState.Activate(item);
}

