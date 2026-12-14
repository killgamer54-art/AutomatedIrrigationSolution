using IrrigationScada.Simulator.Interfaces;

namespace IrrigationScada.Simulator.Systems;

/// <summary>Вентиляція насосної станції: охолоджує приміщення з насосом P-01.</summary>
public class VentilationSystem : IActuator
{
    public bool IsOn { get; private set; }

    public void TurnOn()
    {
        IsOn = true;
        Console.WriteLine("VentilationSystem turned on.");
    }

    public void TurnOff()
    {
        IsOn = false;
        Console.WriteLine("VentilationSystem turned off.");
    }
}
