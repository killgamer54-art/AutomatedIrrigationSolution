namespace IrrigationScada.Components;

/// <summary>
/// ЛР №12: як механізм малюється на мнемосхемі — назва, тема, вид (fan / water)
/// і координати. Аналог SensorView для датчиків.
/// </summary>
public class ActuatorView
{
    public string Name { get; set; } = "";
    public string Topic { get; set; } = "";
    public string Kind { get; set; } = "";
    public int X { get; set; }
    public int Y { get; set; }
}
