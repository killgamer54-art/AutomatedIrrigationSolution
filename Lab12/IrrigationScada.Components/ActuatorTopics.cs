namespace IrrigationScada.Components;

/// <summary>
/// ЛР №12: MQTT-теми станів виконавчих механізмів.
/// Структура: irrigation/9/actuators/&lt;name&gt;/state
/// </summary>
public static class ActuatorTopics
{
    public const string Root = "irrigation/9/actuators";

    public const string Ventilation = Root + "/ventilation/state";
    public const string Irrigation = Root + "/irrigation/state";
}
