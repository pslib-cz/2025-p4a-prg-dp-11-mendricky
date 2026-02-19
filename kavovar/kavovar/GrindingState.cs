namespace kavovar;

/// <summary>
/// Machine is grinding — button cancels the process.
/// </summary>
public class GrindingState : ICoffeeMachineState
{
    public void PressButton(CoffeeMachine machine)
    {
        Console.WriteLine("Mletí zrušeno! Vracím se do režimu čekání.");

        machine.SetState(new IdleState());
    }
}
