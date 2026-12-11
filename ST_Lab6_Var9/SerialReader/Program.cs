// ЛР №6, Варіант 9: читання повідомлення HUM=XX.X;PRESSURE=X.X від ПЛК через COM-порт
using System.Globalization;
using System.IO.Ports;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
string portName = args.Length > 0 ? args[0] : "COM3";

// Параметри порту мають збігатися з налаштуваннями ПЛК: 9600 бод, 8N1
string[] available = SerialPort.GetPortNames();
Console.WriteLine($"Доступні COM-порти: {(available.Length > 0 ? string.Join(", ", available) : "немає")}");

if (available.Contains(portName))
{
    using var port = new SerialPort(portName, 9600, Parity.None, 8, StopBits.One)
    {
        NewLine = "\r\n",        // ПЛК завершує рядок символами $R$N (CR LF)
        ReadTimeout = 5000       // мс; без тайм-ауту ReadLine може чекати вічно
    };
    port.Open();
    Console.WriteLine($"{portName} відкрито (9600, 8N1). Очікування повідомлень...");
    for (int i = 0; i < 10; i++)
    {
        try { Handle(port.ReadLine()); }
        catch (TimeoutException) { Console.WriteLine("Тайм-аут: дані не надійшли за 5 с"); }
    }
}
else
{
    // Режим без обладнання: розбір рядків, які формує ST-програма в симуляції Cscape
    Console.WriteLine($"Порт {portName} відсутній — демонстраційний режим (рядки з симуляції ПЛК)");
    string[] samples =
    {
        "HUM=65.0;PRESSURE=3.2\r\n",
        "HUM=65.5;PRESSURE=3.3\r\n",
        "HUM=66.0;PRESSURE=3.4\r\n",
        "HUM=xx;PRESSURE=3.4\r\n"    // пошкоджене повідомлення
    };
    foreach (var s in samples) Handle(s);
}

static void Handle(string line)
{
    Console.WriteLine($"Отримано: {line.TrimEnd('\r', '\n')}");
    if (TryParseMessage(line, out double hum, out double pressure))
        Console.WriteLine($"  H = {hum:F1} %, P = {pressure:F1} бар");
    else
        Console.WriteLine("  Помилка формату повідомлення");
}

// Розбір "HUM=65.0;PRESSURE=3.2". InvariantCulture потрібна, бо в українській
// локалі десятковий роздільник — кома, і double.Parse("65.0") дасть інше число або виняток.
static bool TryParseMessage(string line, out double hum, out double pressure)
{
    hum = pressure = 0;
    var parts = line.Trim().Split(';');
    if (parts.Length != 2 ||
        !parts[0].StartsWith("HUM=") ||
        !parts[1].StartsWith("PRESSURE="))
        return false;

    return double.TryParse(parts[0]["HUM=".Length..], NumberStyles.Float, CultureInfo.InvariantCulture, out hum)
        && double.TryParse(parts[1]["PRESSURE=".Length..], NumberStyles.Float, CultureInfo.InvariantCulture, out pressure);
}
