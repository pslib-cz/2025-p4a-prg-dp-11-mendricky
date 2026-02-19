namespace kavovar;

/// <summary>
/// Interface for coffee machine state.
/// Each state defines what happens when the button is pressed.
/// </summary>
public interface ICoffeeMachineState
{
    void PressButton(CoffeeMachine machine);
}
