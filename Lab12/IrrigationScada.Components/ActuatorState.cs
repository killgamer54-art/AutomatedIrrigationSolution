namespace IrrigationScada.Components;

/// <summary>
/// ЛР №12: стан виконавчого механізму, отриманий з MQTT-теми
/// irrigation/9/actuators/&lt;name&gt;/state.
/// </summary>
public class ActuatorState
{
    public string Topic { get; set; } = "";
    public bool IsOn { get; set; }
    public string Reason { get; set; } = "";
    public DateTimeOffset ChangedAtUtc { get; set; }
}
