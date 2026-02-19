namespace kavovar;

/// <summary>
/// Machine is pouring hot water — button is disabled for safety.
/// </summary>
public class PouringState : ICoffeeMachineState
{
    public void PressButton(CoffeeMachine machine)
    {
        Console.WriteLine("⚠ Tlačítko je zablokováno! Probíhá nalévání horké vody.");
        // State doesn't change — pouring continues
    }
}
