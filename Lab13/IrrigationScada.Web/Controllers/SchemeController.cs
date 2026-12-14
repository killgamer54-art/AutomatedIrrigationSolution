using IrrigationScada.Web.Data;
using IrrigationScada.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IrrigationScada.Web.Controllers;

// ЛР №9: усі дії контролера доступні лише автентифікованим користувачам
[Authorize]
public class SchemeController : Controller
{
    private readonly LiveValuesCache _cache;
    private readonly ActuatorStateCache _actuatorCache;   // ЛР №12
    private readonly SchemeConfigService _scheme;
    private readonly ApplicationDbContext _db; // нове поле

    public SchemeController(LiveValuesCache cache, ActuatorStateCache actuatorCache,
        SchemeConfigService scheme, ApplicationDbContext db)
    {
        _cache = cache;
        _actuatorCache = actuatorCache;
        _scheme = scheme;
        _db = db; // новий параметр та ініціалізація
    }

    // Мнемосхема
    public IActionResult Index()
    {
        ViewBag.Actuators = _scheme.GetActuators();   // ЛР №12
        return View(_scheme.GetSensors());
    }

    // Поточні значення для оновлення мнемосхеми (викликається з scheme.js)
    [HttpGet]
    public IActionResult Values()
    {
        return Json(_cache.GetAll());
    }

    // ЛР №12: поточні стани механізмів (викликається з scheme.js щосекунди)
    [HttpGet]
    public IActionResult Actuators()
    {
        return Json(_actuatorCache.GetAll());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]                // захист від CSRF
    [Authorize(Policy = "CanSaveReadings")]    // іменована політика на запис у БД
    public async Task<IActionResult> Save()
    {
        string userName = User.Identity?.Name ?? "unknown"; // ЛР №10
        foreach (var sensor in _cache.GetAll())
        {
            _db.SensorSamples.Add(new SensorSample
            {
                Topic = sensor.Topic,
                Value = sensor.Value,
                Unit = sensor.Unit,
                MeasuredAtUtc = sensor.MeasuredAtUtc,
                SavedBy = userName
            });
        }
        await _db.SaveChangesAsync();
        return RedirectToAction("History");
    }

    public async Task<IActionResult> History()
    {
        var samples = await _db.SensorSamples
            .OrderByDescending(s => s.Id)
            .Take(50)
            .ToListAsync();
        return View(samples);
    }
}
