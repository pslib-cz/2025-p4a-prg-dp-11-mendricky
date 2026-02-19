namespace kavovar;

/// <summary>
/// Machine is idle — button shows the drink menu and starts grinding.
/// </summary>
public class IdleState : ICoffeeMachineState
{
    public void PressButton(CoffeeMachine machine)
    {
        Console.WriteLine("=== Nabídka nápojů ===");
        Console.WriteLine("1. Espresso");
        Console.WriteLine("2. Cappuccino");
        Console.WriteLine("3. Lungo");
        Console.WriteLine();
        Console.WriteLine("Vybrán nápoj → spouštím mletí kávy...");

        machine.SetState(new GrindingState());
    }
}
