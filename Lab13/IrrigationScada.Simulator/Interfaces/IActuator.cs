namespace IrrigationScada.Simulator.Interfaces;

/// <summary>ЛР №12: спільний інтерфейс виконавчих механізмів.</summary>
public interface IActuator
{
    bool IsOn { get; }
    void TurnOn();
    void TurnOff();
}
