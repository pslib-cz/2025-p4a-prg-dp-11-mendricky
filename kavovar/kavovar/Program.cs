using kavovar;

var machine = new CoffeeMachine();

// 1) Idle → shows menu, starts grinding
machine.PressButton();

// 2) Grinding → cancels
machine.PressButton();

// 3) Back to idle → shows menu again
machine.PressButton();

// 4) Simulate pouring phase
machine.SetState(new PouringState());

// 5) Button is blocked during pouring
machine.PressButton();
machine.PressButton();

// 6) Pouring done → back to idle
machine.SetState(new IdleState());
machine.PressButton();
