using IrrigationScada.Simulator.Interfaces;

namespace IrrigationScada.Simulator.Systems;

/// <summary>Полив поля: насос P-01 і клапан V-01 подають воду в сектор 1.</summary>
public class IrrigationSystem : IActuator
{
    public bool IsOn { get; private set; }

    public void TurnOn()
    {
        IsOn = true;
        Console.WriteLine("IrrigationSystem turned on.");
    }

    public void TurnOff()
    {
        IsOn = false;
        Console.WriteLine("IrrigationSystem turned off.");
    }
}
