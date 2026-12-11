# Лабораторна робота №6 (ST) — основи промислового обміну даними та послідовні інтерфейси

**Варіант №9:** повідомлення `HUM=XX.X;PRESSURE=XX.X` (приклад `HUM=65.0;PRESSURE=3.2`), кінець рядка CR LF (`$R$N`).
**Виконав:** студент Шкурат К. Ю.

| Файл | Опис |
|---|---|
| `Lab6_Var9_Shkurat.csp` | Проєкт Cscape 10.2 (XL4 Prime, Enhanced IEC), логічний модуль `STBlock1` |
| `STBlock1.st` | Текст ST-програми та оголошення змінних (те саме, що в проєкті) |
| `SerialReader/` | Консольна програма .NET 8 (C#) для читання повідомлення з COM-порту (`System.IO.Ports`) |

## ST-програма
- кожні 2 с (таймер самозапуску `TON1s`) формує рядок `HUM=65.0;PRESSURE=3.2$R$N` через вкладені `CONCAT`;
- формат XX.X будується з десятих часток, бо `ANY_TO_STRING(65.0)` у Cscape дає `'65'`;
- розбирає рядок функціями Horner `STRINGFIND` (позиція з 1) і `STRINGMID` (позиція з 0) та `ANY_TO_REAL`; `parseOK` підтверджує збіг значень;
- самостійне завдання: при `simEnable = TRUE` вологість змінюється на ±0,5 %, тиск на ±0,1 бар (60–70 %), лічильники `msgCounter`, `parseErrors`.

Перевірка: Cscape → Debug → Start Simulation.

## C#
Параметри порту: 9600 бод, 8N1, `NewLine = "\r\n"`, `ReadTimeout = 5000`. Числа розбираються з `CultureInfo.InvariantCulture`.
Запуск: `dotnet run --project SerialReader [COMx]`. Якщо порту немає — демонстраційний режим із рядками, отриманими в симуляції Cscape.
