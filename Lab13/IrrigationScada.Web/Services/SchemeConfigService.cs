using IrrigationScada.Components;

namespace IrrigationScada.Web.Services;

/// <summary>
/// Конфігурація мнемосхеми системи зрошення: розташування датчиків і аварійні пороги.
/// </summary>
public class SchemeConfigService
{
    private readonly List<SensorView> _sensors = new()
    {
        new() { Name = "Тиск у магістралі",   Topic = SensorTopics.Pressure,     Unit = "bar",  X = 150, Y = 40,  Max = 5 },
        new() { Name = "Витрата води",        Topic = SensorTopics.FlowRate,     Unit = "m3/h", X = 360, Y = 40,  Max = 20 },
        new() { Name = "Вологість ґрунту",    Topic = SensorTopics.SoilMoisture, Unit = "%",    X = 560, Y = 230, Max = 80 },
        new() { Name = "Температура повітря", Topic = SensorTopics.Temperature,  Unit = "C",    X = 560, Y = 40,  Max = 28 }
    };

    // ЛР №12: виконавчі механізми на мнемосхемі (вільна зона під насосом і магістраллю)
    private readonly List<ActuatorView> _actuators = new()
    {
        new() { Name = "Вентиляція насосної", Topic = ActuatorTopics.Ventilation, Kind = "fan",   X = 20,  Y = 255 },
        new() { Name = "Полив (P-01, V-01)",  Topic = ActuatorTopics.Irrigation,  Kind = "water", X = 230, Y = 255 }
    };

    public IReadOnlyList<SensorView> GetSensors() => _sensors;

    public IReadOnlyList<ActuatorView> GetActuators() => _actuators;

    // ЛР №11: зміна аварійного порогу (сторінка Settings для Technician/Admin)
    public bool UpdateMax(string topic, int max)
    {
        foreach (SensorView sensor in _sensors)
        {
            if (sensor.Topic == topic)
            {
                sensor.Max = max;
                return true;
            }
        }
        return false;
    }
}
