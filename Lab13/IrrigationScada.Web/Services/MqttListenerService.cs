using System.Text.Json;
using IrrigationScada.Components;
using IrrigationScada.Web.Notifications;
using MQTTnet;
using MQTTnet.Client;

namespace IrrigationScada.Web.Services;

/// <summary>
/// Фонова служба: підписується на теми irrigation/+/sensors/# і irrigation/+/actuators/#,
/// оновлює LiveValuesCache (датчики) і ActuatorStateCache (механізми, ЛР №12).
/// Повністю асинхронна: без .Wait(), .Result і Thread.Sleep — потік пулу не блокується,
/// і запуск вебзастосунку не затримується.
/// </summary>
public class MqttListenerService : BackgroundService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly LiveValuesCache _cache;
    private readonly ActuatorStateCache _actuatorCache;
    private readonly AlarmMonitor _alarms;   // ЛР №13
    private readonly IConfiguration _config;
    private readonly ILogger<MqttListenerService> _logger;

    public MqttListenerService(LiveValuesCache cache, ActuatorStateCache actuatorCache,
        AlarmMonitor alarms, IConfiguration config, ILogger<MqttListenerService> logger)
    {
        _cache = cache;
        _actuatorCache = actuatorCache;
        _alarms = alarms;
        _config = config;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new MqttFactory();
        using var client = factory.CreateMqttClient();

        // ЛР №13: обробник став async — чекає відправки сповіщення
        client.ApplicationMessageReceivedAsync += async e =>
        {
            try
            {
                string topic = e.ApplicationMessage.Topic;
                string json = e.ApplicationMessage.ConvertPayloadToString();

                // ЛР №12: стан виконавчих механізмів приходить в окремих темах
                if (topic.Contains("/actuators/"))
                {
                    var actuatorPayload = JsonSerializer.Deserialize<ActuatorPayload>(json, JsonOptions);
                    if (actuatorPayload is not null)
                    {
                        _actuatorCache.Update(new ActuatorState
                        {
                            Topic = topic,
                            IsOn = actuatorPayload.IsOn,
                            Reason = actuatorPayload.Reason,
                            ChangedAtUtc = actuatorPayload.ChangedAtUtc
                        });
                    }
                    return;
                }

                var payload = JsonSerializer.Deserialize<SensorPayload>(json, JsonOptions);
                if (payload is not null)
                {
                    var reading = new SensorReading(
                        e.ApplicationMessage.Topic, payload.Value, payload.Unit, payload.MeasuredAtUtc);
                    _cache.Update(reading);          // спершу мнемосхема
                    await _alarms.CheckAsync(reading); // потім серверна перевірка порогу (ЛР №13)
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Не вдалося обробити повідомлення в темі {Topic}", e.ApplicationMessage.Topic);
            }
        };

        var options = new MqttClientOptionsBuilder()
            .WithTcpServer(_config["Mqtt:Host"] ?? "127.0.0.1", int.Parse(_config["Mqtt:Port"] ?? "1883"))
            .WithClientId($"irrigation-scada-{Guid.NewGuid():N}")
            .Build();

        string sensorFilter = _config["Mqtt:TopicFilter"] ?? SensorTopics.All;
        string actuatorFilter = _config["Mqtt:ActuatorTopicFilter"] ?? "irrigation/+/actuators/#";
        var subscribeOptions = factory.CreateSubscribeOptionsBuilder()
            .WithTopicFilter(f => f.WithTopic(sensorFilter))
            .WithTopicFilter(f => f.WithTopic(actuatorFilter))   // ЛР №12
            .Build();

        // Підключення з повторними спробами, поки застосунок працює (await замість .Wait())
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (!client.IsConnected)
                {
                    await client.ConnectAsync(options, stoppingToken);
                    await client.SubscribeAsync(subscribeOptions, stoppingToken);
                    _logger.LogInformation("Підписано на {Sensors} і {Actuators}", sensorFilter, actuatorFilter);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning("MQTT-брокер недоступний: {Message}", ex.Message);
            }

            // Асинхронна пауза між перевірками з'єднання (замість Thread.Sleep(5000))
            try { await Task.Delay(5000, stoppingToken); }
            catch (OperationCanceledException) { break; }
        }
    }

    // ЛР №12: JSON зі станом механізму {"isOn":true,"reason":"...","changedAtUtc":"..."}
    private class ActuatorPayload
    {
        public bool IsOn { get; set; }
        public string Reason { get; set; } = "";
        public DateTimeOffset ChangedAtUtc { get; set; }
    }
}
