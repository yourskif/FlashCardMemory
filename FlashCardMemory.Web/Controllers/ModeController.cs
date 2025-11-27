using FlashCardMemory.Web.Models;
using FlashCardMemory.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlashCardMemory.Web.Controllers
{
    public class ModeController : Controller
    {
        private readonly IUserSession _userSession;

        public ModeController(IUserSession userSession)
        {
            _userSession = userSession;
        }

        // GET: /Mode
        [HttpGet]
        public IActionResult Index()
        {
            // Беремо значення з сесії (може бути null, якщо ще не вибирали)
            AppMode? storedMode = _userSession.AppMode;

            var currentMode = storedMode.HasValue
                ? storedMode.Value
                : AppMode.User;

            ViewBag.AppMode = currentMode;
            return View();
        }

        // POST: /Mode
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(AppMode mode)
        {
            // формально, щоб задовольнити аналізатор S6967
            if (!ModelState.IsValid)
            {
                ViewBag.AppMode = AppMode.User;
                return View();
            }

            // зберігаємо вибір у сесії
            _userSession.AppMode = mode;

            if (mode == AppMode.Admin)
            {
                // перехід у меню адміністратора
                return RedirectToAction("Index", "Admin");
            }

            // режим користувача → одразу до вибору режиму тренування
            return RedirectToAction("Options", "Training");
        }
    }
}
