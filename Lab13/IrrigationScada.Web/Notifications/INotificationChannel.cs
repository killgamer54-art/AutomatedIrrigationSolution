namespace IrrigationScada.Web.Notifications;

/// <summary>ЛР №13: канал сповіщень — уміє відправити текст і сказати, чи вдалося.</summary>
public interface INotificationChannel
{
    string Name { get; }
    bool IsConfigured { get; }
    Task<bool> SendAsync(string message);
}
