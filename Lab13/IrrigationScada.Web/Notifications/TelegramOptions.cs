namespace IrrigationScada.Web.Notifications;

/// <summary>ЛР №13: розділ "Telegram" конфігурації. Токен і chat id — у User Secrets.</summary>
public class TelegramOptions
{
    public bool Enabled { get; set; }
    public string BotToken { get; set; } = "";
    public string ChatId { get; set; } = "";
}
