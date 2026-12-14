# Лабораторна робота №12 — додавання виконавчих механізмів на мнемосхему

**Варіант №9:** система зрошення сільськогосподарських угідь.
**Виконав:** студент Шкурат К. Ю.

Рішення продовжує лабораторну роботу №11 (папка `Lab11`). Симулятор за показами датчиків вмикає й вимикає вентиляцію насосної станції та полив поля за правилами з гістерезисом, публікує стан механізмів у MQTT (тільки зміни, з прапорцем retain), вебзастосунок приймає стан і показує на мнемосхемі картки «УВІМК / ВИМК». Міграція бази даних не потрібна: стан механізмів зберігається лише в пам'яті.

## Правила спрацювання

| Механізм | Датчик | Вмикається | Вимикається | Тема стану |
|---|---|---|---|---|
| Вентиляція насосної | Температура повітря (`irrigation/9/sensors/temperature`) | ≥ 30 °C | ≤ 22 °C | `irrigation/9/actuators/ventilation/state` |
| Полив (насос P-01, клапан V-01) | Вологість ґрунту (`irrigation/9/sensors/soil_moisture`) | ≤ 30 % | ≥ 60 % | `irrigation/9/actuators/irrigation/state` |

Повідомлення стану: `{"isOn":true,"reason":"Temperature = 30,1, above 30","changedAtUtc":"..."}` (кома в числі — українська локаль Windows).

## Змінені та створені файли

| Проєкт | Файл | Зміна |
|---|---|---|
| Components (аналог Models) | `ActuatorState.cs` (новий) | Стан механізму з MQTT: Topic, IsOn, Reason, ChangedAtUtc |
| | `ActuatorView.cs` (новий) | Опис картки на мнемосхемі: Name, Topic, Kind (fan/water), X, Y |
| | `ActuatorTopics.cs` (новий) | Константи тем `irrigation/9/actuators/.../state` |
| Simulator | `Interfaces/IActuator.cs` (новий) | Інтерфейс IsOn / TurnOn / TurnOff (як в еталонному коміті — папка Interfaces) |
| | `Systems/VentilationSystem.cs`, `Systems/IrrigationSystem.cs` (нові) | Реалізують IActuator, `IsOn { get; private set; }` |
| | `Sensors/SimSensor.cs` (винесено з Program.cs) | Додано Name і Drift (вплив механізмів на датчик) |
| | `Mqtt/ActuatorConfiguration.cs` (новий) | Правило: датчик + механізм + тема + пороги OnLevel/OffLevel + OnWhenAbove; `Evaluate()` |
| | `Program.cs` | `CreateSensors`, `CreateActuators`, `RunSimulationAsync`, `UpdateActuatorAsync` (публікація лише змін, retain), `ApplyActuatorEffects` |
| Web | `appsettings.json` | `Mqtt:TopicFilter`, `Mqtt:ActuatorTopicFilter = irrigation/+/actuators/#` |
| | `Services/ActuatorStateCache.cs` (новий) | ConcurrentDictionary тема → стан |
| | `Program.cs` | `AddSingleton<ActuatorStateCache>()` |
| | `Services/MqttListenerService.cs` | Другий фільтр підписки; розбір `/actuators/` у `ActuatorPayload` |
| | `Services/SchemeConfigService.cs` | Список `_actuators`, `GetActuators()` |
| | `Controllers/SchemeController.cs` | `ViewBag.Actuators`, дія `GET /Scheme/Actuators` |
| | `Views/Scheme/Index.cshtml` | Цикл карток `.actuator` |
| | `wwwroot/css/site.css` | Стилі карток, анімації `actuator-spin` і `actuator-pulse` |
| | `Views/_ViewImports.cshtml` | `@using IrrigationScada.Components` для ActuatorView |
| | `wwwroot/js/scheme.js` | `showActuator`, `refreshActuators` щосекунди, час останнього перемикання |

## Відмінності від методички

- Теми мають корінь `irrigation/9/...` (як у попередніх роботах варіанта 9), а не `greenhouse/1/...`; фільтри `irrigation/+/sensors/#` і `irrigation/+/actuators/#`.
- Бібліотека моделей — `IrrigationScada.Components`, класи симулятора — у просторі імен `IrrigationScada.Simulator.*`.
- Керуючі датчики: температура повітря (вентиляція) і вологість ґрунту (полив) — датчики «всередині» об'єкта варіанта 9.
- Контур замкнений і в симуляторі: увімкнений полив піднімає вологість ґрунту (+2 %/крок), вимкнений — ґрунт підсихає (−0,6 %/крок); вентиляція знижує температуру (−0,6 °C/крок), без неї вона росте (+0,25 °C/крок). Тому механізми перемикаються регулярно, а не лише випадково.
- Додаткове завдання: у картці показано час останнього перемикання (`changedAtUtc`).

## Запуск

1. Mosquitto на `127.0.0.1:1883`.
2. Visual Studio: Multiple startup projects — `IrrigationScada.Web` і `IrrigationScada.Simulator`.
3. Увійти будь-яким користувачем і відкрити мнемосхему.
