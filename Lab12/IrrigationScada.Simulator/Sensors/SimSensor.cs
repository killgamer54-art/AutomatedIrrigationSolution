namespace IrrigationScada.Simulator.Sensors;

/// <summary>
/// Датчик із випадковим блуканням значення в заданих межах.
/// ЛР №12: Drift — систематична зміна за крок, яку задає стан механізмів
/// (полив підвищує вологість, вентиляція знижує температуру), тобто контур замкнений.
/// </summary>
public class SimSensor(string name, string topic, string unit, double initial, double min, double max, double step)
{
    public string Name { get; } = name;
    public string Topic { get; } = topic;
    public string Unit { get; } = unit;
    public double Value { get; private set; } = initial;
    public double Drift { get; set; }

    public void Step(Random random)
    {
        Value = Math.Clamp(Value + Drift + (random.NextDouble() * 2 - 1) * step, min, max);
    }
}
