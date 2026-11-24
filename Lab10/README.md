# Лабораторна робота №10 — автентифікація оператора SCADA-системи: політика паролів, блокування облікового запису, тривалість сеансу та журнал входів

**Варіант №9:** система зрошення сільськогосподарських угідь.
**Виконав:** студент Шкурат К. Ю.

ASP.NET Core MVC (.NET 8), ASP.NET Core Identity, EF Core + SQL Server LocalDB, MQTTnet 4.
Рішення продовжує лабораторну роботу №9 (папка `Lab9`). Симулятор і бібліотека класів не змінювались.

## Змінені та створені файли вебпроєкту `IrrigationScada.Web`

| Файл | Зміна |
|---|---|
| `Program.cs` | Політика паролів (`RequiredLength = 8`, `RequireDigit = true`, без вимоги великих літер і спецсимволів); блокування (`MaxFailedAccessAttempts = 3`, `DefaultLockoutTimeSpan = 5 хв`, `AllowedForNewUsers = true`); `ConfigureApplicationCookie` (`IrrigationScada.Auth`, `HttpOnly`, `ExpireTimeSpan = 20 хв`, `SlidingExpiration`, `LoginPath`, `AccessDeniedPath`); `AllowAnonymousToAreaPage` для Login і Register |
| `Areas/Identity/Pages/Account/Login.cshtml(.cs)` | Сторінка входу (scaffold): `PasswordSignInAsync(..., lockoutOnFailure: true)`, запис кожної спроби в `LoginEvents`, метод `GetResultText` |
| `Areas/Identity/Pages/Account/Register.cshtml(.cs)` | Сторінка реєстрації (scaffold), помилки політики паролів виводяться у формі |
| `Areas/Identity/Pages/Account/Logout.cshtml(.cs)`, `Lockout.cshtml(.cs)` | Вихід і сторінка «Обліковий запис заблоковано» |
| `Areas/Identity/Pages/_ViewStart.cshtml`, `_ViewImports.cshtml`, `Account/_ViewImports.cshtml` | Службові файли scaffold-сторінок |
| `Data/LoginEvent.cs` | Модель запису журналу: `UserName`, `Succeeded`, `Result`, `IpAddress`, `TimeUtc` |
| `Data/ApplicationDbContext.cs` | `DbSet<LoginEvent> LoginEvents` |
| `Data/SensorSample.cs` | Нове поле `SavedBy` |
| `Controllers/SchemeController.cs` | `Save()` записує `SavedBy = User.Identity?.Name` |
| `Views/Scheme/History.cshtml` | Колонка «Хто зберіг» |
| `Controllers/JournalController.cs`, `Views/Journal/Index.cshtml` | Сторінка `/Journal` — останні 100 спроб входу, невдалі підсвічені `table-danger` |
| `Views/Shared/_Layout.cshtml` | Пункт меню «Журнал входів» |
| `Data/Migrations/20261124120000_LoginJournalAndSavedBy.cs` | Міграція: таблиця `LoginEvents`, колонка `SavedBy` (+ оновлений `ApplicationDbContextModelSnapshot.cs`) |

Назву cookie змінено з `GreenhouseScada.Auth` (методичка) на `IrrigationScada.Auth` відповідно до теми варіанта.

## Перевірка

1. Запустити Mosquitto (`127.0.0.1:1883`), `IrrigationScada.Simulator` і `IrrigationScada.Web`; застосувати міграцію (`Update-Database` або кнопка «Apply Migrations»).
2. Реєстрація з паролем `abc` / `abcdefgh` → помилки політики паролів.
3. Тричі ввести неправильний пароль → сторінка Lockout; у `dbo.AspNetUsers` заповнено `LockoutEnd`, `AccessFailedCount`.
4. DevTools → Application → Cookies: `IrrigationScada.Auth` з прапорцем HttpOnly.
5. `/Journal` — усі спроби входу, невдалі червоні.
6. Двома користувачами натиснути «Зберегти показання» → на `/Scheme/History` у колонці «Хто зберіг» різні імена.
