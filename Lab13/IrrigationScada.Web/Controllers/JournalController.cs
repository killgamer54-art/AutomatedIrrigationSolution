using IrrigationScada.Web.Data;
using IrrigationScada.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IrrigationScada.Web.Controllers
{
    [Authorize(Roles = AppRoles.Admin)]   // ЛР №11: журнал входів бачить лише адміністратор
    public class JournalController : Controller
    {
        private readonly ApplicationDbContext _db;

        public JournalController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            List<LoginEvent> events = _db.LoginEvents
                .OrderByDescending(e => e.Id)
                .Take(100)
                .ToList();
            return View(events);
        }
    }
}
