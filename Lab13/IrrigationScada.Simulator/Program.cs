using System.Text;
using System.Text.Json;
using IrrigationScada.Components;
using IrrigationScada.Simulator.Mqtt;
using IrrigationScada.Simulator.Sensors;
using IrrigationScada.Simulator.Systems;
using MQTTnet;
using MQTTnet.Client;

// Симулятор технологічного об'єкта: система зрошення с/г угідь (Варіант №9).
// Кожні 2 секунди публікує показання датчиків у MQTT-брокер Mosquitto (127.0.0.1:1883).
// ЛР №12: після кожного вимірювання перевіряє правила й керує механізмами.

Console.OutputEncoding = Encoding.UTF8;

var random = new Random();
SimSensor[] sensors = CreateSensors();
ActuatorConfiguration[] actuators = CreateActuators(sensors);

var factory = new MqttFactory();
using var client = factory.CreateMqttClient();
var options = new MqttClientOptionsBuilder()
    .WithTcpServer("127.0.0.1", 1883)
    .WithClientId("irrigation-simulator")
    .Build();

await client.ConnectAsync(options);
Console.WriteLine("Симулятор підключено до MQTT-брокера. Ctrl+C — завершення.");

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

await RunSimulationAsync(client, sensors, actuators, random, cts.Token);
await client.DisconnectAsync();

static SimSensor[] CreateSensors() =>
[
    new("Soil moisture", SensorTopics.SoilMoisture, "%",    45.0, 20, 90,  2.0),
    new("Pressure",      SensorTopics.Pressure,     "bar",   4.0,  0,  6,  0.2),
    new("Flow rate",     SensorTopics.FlowRate,     "m3/h", 12.5,  0, 25,  1.0),
    new("Temperature",   SensorTopics.Temperature,  "C",    26.0, 15, 35,  0.8)
];

// ЛР №12: правила спрацювання механізмів (таблиця правил у README)
static ActuatorConfiguration[] CreateActuators(SimSensor[] sensors)
{
    SimSensor soilMoisture = sensors[0];
    SimSensor temperature = sensors[3];

    return
    [
        new("Ventilation", new VentilationSystem(), temperature,
            ActuatorTopics.Ventilation, onLevel: 30, offLevel: 22, onWhenAbove: true),
        new("Irrigation", new IrrigationSystem(), soilMoisture,
            ActuatorTopics.Irrigation, onLevel: 30, offLevel: 60, onWhenAbove: false)
    ];
}

static async Task RunSimulationAsync(IMqttClient client, SimSensor[] sensors,
    ActuatorConfiguration[] actuators, Random random, CancellationToken token)
{
    for (int iteration = 1; !token.IsCancellationRequested; iteration++)
    {
        Console.WriteLine($"Iteration {iteration}.");

        ApplyActuatorEffects(sensors, actuators);
        foreach (var sensor in sensors)
        {
            await PublishSensorReadingAsync(client, sensor, random);
        }

        foreach (var actuator in actuators)
        {
            await UpdateActuatorAsync(client, actuator);
        }

        Console.WriteLine();
        try { await Task.Delay(TimeSpan.FromSeconds(2), token); }
        catch (TaskCanceledException) { break; }
    }
}

// ЛР №12 (зворотний зв'язок): полив піднімає вологість ґрунту, без поливу ґрунт підсихає;
// вентиляція знижує температуру в насосній, без неї температура повільно росте.
static void ApplyActuatorEffects(SimSensor[] sensors, ActuatorConfiguration[] actuators)
{
    sensors[3].Drift = actuators[0].Actuator.IsOn ? -0.6 : 0.25;
    sensors[0].Drift = actuators[1].Actuator.IsOn ? 2.0 : -0.6;
}

static async Task UpdateActuatorAsync(IMqttClient client, ActuatorConfiguration configuration)
{
    string? reason = configuration.Evaluate();
    bool isOn = configuration.Actuator.IsOn;

    // Публікуємо тільки зміну стану (і перший стан після запуску)
    if (reason is null && configuration.PublishedState == isOn)
    {
        return;
    }

    string payload = JsonSerializer.Serialize(new
    {
        isOn = isOn,
        reason = reason ?? "initial state",
        changedAtUtc = DateTimeOffset.UtcNow
    });

    // Retain: брокер зберігає останній стан, і веб бачить його одразу після підключення
    var message = new MqttApplicationMessageBuilder()
        .WithTopic(configuration.Topic)
        .WithPayload(payload)
        .WithRetainFlag()
        .Build();

    await client.PublishAsync(message, CancellationToken.None);
    configuration.PublishedState = isOn;

    Console.WriteLine($"Published {configuration.Topic} -> {payload}");
}

static async Task PublishSensorReadingAsync(IMqttClient client, SimSensor sensor, Random random)
{
    sensor.Step(random);
    string payload = JsonSerializer.Serialize(new
    {
        value = Math.Round(sensor.Value, 2),
        unit = sensor.Unit,
        measuredAtUtc = DateTimeOffset.UtcNow
    });

    var message = new MqttApplicationMessageBuilder()
        .WithTopic(sensor.Topic)
        .WithPayload(payload)
        .Build();
    await client.PublishAsync(message, CancellationToken.None);
    Console.WriteLine($"{sensor.Topic} {payload}");
}
