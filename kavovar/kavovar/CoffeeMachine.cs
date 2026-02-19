namespace kavovar;

/// <summary>
/// Main coffee machine class (context).
/// Holds the current state and delegates button presses to it.
/// No if/switch branching — everything is handled by the state.
/// </summary>
public class CoffeeMachine
{
    private ICoffeeMachineState _state;

    public CoffeeMachine()
    {
        _state = new IdleState();
    }

    public void SetState(ICoffeeMachineState newState)
    {
        _state = newState;
        Console.WriteLine($"  [Stav změněn na: {_state.GetType().Name}]");
    }

    public void PressButton()
    {
        Console.WriteLine($"\n>> Tlačítko stisknuto (stav: {_state.GetType().Name})");
        _state.PressButton(this);
    }
}
