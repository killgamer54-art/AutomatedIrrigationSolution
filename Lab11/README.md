# Лабораторна робота №11 — рольове розмежування доступу в SCADA-системі: ролі Administrator, Operator і Technician, політики авторизації та керування користувачами

**Варіант №9:** система зрошення сільськогосподарських угідь.
**Виконав:** студент Шкурат К. Ю.

Рішення продовжує лабораторну роботу №10 (папка `Lab10`). Міграція не потрібна: таблиці `AspNetRoles` і `AspNetUserRoles` уже створені схемою Identity. Симулятор і бібліотека класів не змінювались.

## Матриця прав доступу

| Дія / сторінка | Operator | Technician | Admin | Правило в коді |
|---|---|---|---|---|
| Мнемосхема та поточні значення | так | так | так | `[Authorize]` |
| Історія показань | так | так | так | `[Authorize]` |
| Збереження показань | так | так | так | політика `CanSaveReadings` |
| Зміна порогів тривоги (`/Settings`) | — | так | так | політика `CanConfigure` |
| Журнал входів (`/Journal`) | — | — | так | `Roles = AppRoles.Admin` |
| Керування користувачами та ролями (`/Users`) | — | — | так | `Roles = AppRoles.Admin` |

## Змінені та створені файли `IrrigationScada.Web`

| Файл | Зміна |
|---|---|
| `Program.cs` | `.AddRoles<IdentityRole>()`; політики `CanSaveReadings` (Operator/Technician/Admin) і `CanConfigure` (Technician/Admin); виклик `IdentitySeeder.SeedAsync` після `Build()`; `SecurityStampValidatorOptions.ValidationInterval = 1 хв` |
| `appsettings.Development.json` (новий) | Обліковий запис першого адміністратора `admin@irrigation.local` / `Admin12345` (лише для розробки) |
| `Security/AppRoles.cs` (новий) | Константи ролей Admin, Operator, Technician |
| `Security/IdentitySeeder.cs` (новий) | Створення ролей і адміністратора під час запуску (ідемпотентно) |
| `Areas/Identity/Pages/Account/Register.cshtml.cs` | Новий користувач отримує роль Operator до `SignInAsync` |
| `Controllers/JournalController.cs` | `[Authorize(Roles = AppRoles.Admin)]` |
| `Controllers/SchemeController.cs` | Політику `CanReadSavings` перейменовано на `CanSaveReadings` (як у методичці) |
| `Services/SchemeConfigService.cs` | Метод `UpdateMax(topic, max)` |
| `Controllers/SettingsController.cs`, `Views/Settings/Index.cshtml` (нові) | Сторінка порогів тривоги, політика `CanConfigure`, перевірка діапазону −50…150 |
| `Models/UserRoleRow.cs`, `Controllers/UsersController.cs`, `Views/Users/Index.cshtml` (нові) | Сторінка керування ролями; заборона знімати власну роль Admin; `UpdateSecurityStampAsync` |
| `Views/_ViewImports.cshtml`, `Areas/Identity/Pages/_ViewImports.cshtml` | `@using ...Models`, `@using ...Security` |
| `Views/Shared/_Layout.cshtml` | Пункти меню «Налаштування», «Користувачі», «Журнал входів» залежно від ролі |
| `Views/Shared/_LoginPartial.cshtml` | Позначка ролі біля імені користувача |

Пароль адміністратора в `appsettings.Development.json` — навчальне значення для локальної бази LocalDB; у реальній системі його зберігають у User Secrets або змінних середовища.
