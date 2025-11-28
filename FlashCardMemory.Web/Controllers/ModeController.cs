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

        /// <summary>
        /// GET: /Mode
        /// Головна сторінка вибору режиму застосунку.
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            var vm = new AppModeViewModel
            {
                // Якщо в сесії вже є режим — показуємо його,
                // інакше за замовчуванням User.
                SelectedMode = _userSession.AppMode,
                Message = null
            };

            return View(vm);
        }

        /// <summary>
        /// POST: /Mode
        /// Обробка вибору режиму.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(AppModeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Message = "Оберіть режим застосунку.";
                return View(model);
            }

            // Зберігаємо обраний режим у «сесії» користувача
            _userSession.AppMode = model.SelectedMode;
            // При зміні режиму очищаємо поточного користувача
            _userSession.CurrentUserId = null;

            // Навігація за логікою, як у WinForms:
            if (model.SelectedMode == AppMode.User)
            {
                // Спочатку вибір користувача
                return RedirectToAction("Index", "Users");
            }

            if (model.SelectedMode == AppMode.Admin)
            {
                // Меню адміністратора
                return RedirectToAction("Index", "Admin");
            }

            // Запасний варіант — на стартову сторінку
            return RedirectToAction("Index", "Home");
        }
    }
}
