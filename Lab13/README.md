# Лабораторна робота №13 — відправлення повідомлень через Telegram

**Варіант №9:** система зрошення сільськогосподарських угідь.
**Виконав:** студент Шкурат К. Ю.

Рішення продовжує лабораторну роботу №12 (папка `Lab12`). Симулятор і бібліотека не змінювались — усі зміни у вебпроєкті `IrrigationScada.Web`. Пороги датчиків тепер перевіряються на сервері (`AlarmMonitor`), а повідомлення про аварію і повернення до норми надходять одночасно в Telegram-бот і в лог застосунку.

```
MQTT-брокер
  ↓
MqttListenerService ── оновлює LiveValuesCache
  ↓ кожне нове значення
AlarmMonitor ── порівнює з порогом із SchemeConfigService, пам'ятає стан датчика
  ↓ тільки при зміні стану «норма → аварія» або «аварія → норма» (Cooldown 1 хв)
NotificationService
  ├── TelegramChannel → бот → телефон
  └── LogChannel → рядок «СПОВІЩЕННЯ» у лозі
```

## Створені та змінені файли (`IrrigationScada.Web`)

| Файл | Дія |
|---|---|
| `Notifications/INotificationChannel.cs` | новий: спільний інтерфейс каналу (Name, IsConfigured, SendAsync) |
| `Notifications/TelegramOptions.cs` | новий: Enabled, BotToken, ChatId |
| `Notifications/TelegramChannel.cs` | новий: POST `sendMessage` Telegram Bot API, без винятків, URL з токеном не логується |
| `Notifications/LogChannel.cs` | новий: резервний канал — запис у лог |
| `Notifications/NotificationService.cs` | новий: розсилка в усі налаштовані канали |
| `Notifications/AlarmMonitor.cs` | новий: стан кожного датчика, повідомлення лише при зміні стану, Cooldown 1 хв |
| `Controllers/NotificationsController.cs` | новий: сторінка `/Notifications` і кнопка тесту (політика CanConfigure) |
| `Views/Notifications/Index.cshtml` | новий: таблиця каналів і форма тесту |
| `Services/MqttListenerService.cs` | обробник став `async`, після оновлення кешу викликає `AlarmMonitor.CheckAsync` |
| `Program.cs` | `Configure<TelegramOptions>`, `AddHttpClient`, два `INotificationChannel`, `NotificationService`, `AlarmMonitor` |
| `appsettings.json` | розділ `Telegram` з порожніми значеннями; `System.Net.Http.HttpClient: Warning` (токен не потрапляє в лог) |
| `Views/Shared/_Layout.cshtml` | пункт меню Notifications для Technician і Admin |

## Токен

Токен і chat id зберігаються в **User Secrets** (`%APPDATA%\Microsoft\UserSecrets\<UserSecretsId>\secrets.json`), а не в репозиторії:

```
dotnet user-secrets set "Telegram:BotToken" "<токен>"
dotnet user-secrets set "Telegram:ChatId" "<chat id>"
```

## Запуск

1. Mosquitto на `127.0.0.1:1883`.
2. Visual Studio: Multiple startup projects — `IrrigationScada.Web` і `IrrigationScada.Simulator` (режим Development).
3. Увійти як Technician або Admin, відкрити «Notifications» і натиснути «Надіслати тестове повідомлення».
