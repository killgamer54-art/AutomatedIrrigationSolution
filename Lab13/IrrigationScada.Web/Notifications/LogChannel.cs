namespace IrrigationScada.Web.Notifications;

/// <summary>ЛР №13: резервний канал — запис у лог застосунку. Налаштувань не потребує.</summary>
public class LogChannel : INotificationChannel
{
    private readonly ILogger<LogChannel> _logger;

    public LogChannel(ILogger<LogChannel> logger)
    {
        _logger = logger;
    }

    public string Name => "Журнал";

    public bool IsConfigured => true;

    public Task<bool> SendAsync(string message)
    {
        _logger.LogWarning("СПОВІЩЕННЯ: {Message}", message);
        return Task.FromResult(true);
    }
}
