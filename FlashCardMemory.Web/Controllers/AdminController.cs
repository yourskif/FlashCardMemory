using System;
using System.Linq;
using Domain.Entities;
using FlashCardMemory.Persistence.Data;
using FlashCardMemory.Web.Configuration;
using FlashCardMemory.Web.Models;
using FlashCardMemory.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlashCardMemory.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly FlashcardsDbContext _db;
        private readonly IUserSession _userSession;

        public AdminController(FlashcardsDbContext db, IUserSession userSession)
        {
            _db = db;
            _userSession = userSession;
        }

        // --------------------- Допоміжні перевірки ---------------------

        private IActionResult? EnsureAdminMode()
        {
            if (_userSession.AppMode != AppMode.Admin)
            {
                return RedirectToAction("Index", "Mode");
            }

            return null;
        }

        private IActionResult? EnsureGlobalAdmin()
        {
            if (!_userSession.IsGlobalAdmin)
            {
                // Не глобальний адмін – просимо залогінитись
                return RedirectToAction(nameof(GlobalLogin));
            }

            return null;
        }

        // --------------------- Головне адмін-меню ----------------------

        public IActionResult Index()
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            ViewBag.IsGlobalAdmin = _userSession.IsGlobalAdmin;
            return View();
        }

        // --------------------- Вхід / вихід глобального адміна ---------

        [HttpGet]
        public IActionResult GlobalLogin()
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            if (_userSession.IsGlobalAdmin)
            {
                // Уже глобальний адмін – нема сенсу знову вводити логін/пароль
                return RedirectToAction(nameof(Index));
            }

            return View(new GlobalAdminLoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GlobalLogin(GlobalAdminLoginViewModel model)
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var settings = SettingsManager.Load();

            if (string.Equals(model.Login, settings.GlobalAdminLogin, StringComparison.Ordinal)
                && string.Equals(model.Password, settings.GlobalAdminPassword, StringComparison.Ordinal))
            {
                _userSession.IsGlobalAdmin = true;
                TempData["Message"] = "Вхід як глобальний адміністратор виконано.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Невірний логін або пароль глобального адміністратора.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GlobalLogout()
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            _userSession.IsGlobalAdmin = false;
            TempData["Message"] = "Вихід з режиму глобального адміністратора.";
            return RedirectToAction(nameof(Index));
        }

        // --------------------- Картки (звичайний адмін) ----------------

        public IActionResult Cards()
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            var cards = _db.Cards
                .OrderBy(c => c.Id)
                .ToList();

            return View(cards);
        }

        public IActionResult CreateCard()
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            var card = new Card
            {
                NextShowTime = DateTime.Now
            };

            return View(card);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateCard(Card card)
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            if (!ModelState.IsValid)
            {
                return View(card);
            }

            _db.Cards.Add(card);
            _db.SaveChanges();

            return RedirectToAction(nameof(Cards));
        }

        public IActionResult EditCard(int id)
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            var card = _db.Cards.FirstOrDefault(c => c.Id == id);
            if (card == null)
            {
                return NotFound();
            }

            return View(card);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditCard(Card card)
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            if (!ModelState.IsValid)
            {
                return View(card);
            }

            _db.Cards.Update(card);
            _db.SaveChanges();

            return RedirectToAction(nameof(Cards));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCard(int id)
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            var card = _db.Cards.FirstOrDefault(c => c.Id == id);
            if (card != null)
            {
                _db.Cards.Remove(card);
                _db.SaveChanges();
            }

            return RedirectToAction(nameof(Cards));
        }

        // --------------------- Користувачі (тільки глобальний адмін) ---

        public IActionResult Users()
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            if (EnsureGlobalAdmin() is IActionResult redirectGlobal)
            {
                return redirectGlobal;
            }

            var users = _db.Users
                .OrderBy(u => u.Id)
                .Select(u => new UserWithCardCountViewModel
                {
                    Id = u.Id,
                    Name = u.Name,
                    CardCount = _db.Cards.Count(c => c.UserId == u.Id)
                })
                .ToList();

            return View(users);
        }

        public IActionResult CreateUser()
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            if (EnsureGlobalAdmin() is IActionResult redirectGlobal)
            {
                return redirectGlobal;
            }

            return View(new User());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateUser(User user)
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            if (EnsureGlobalAdmin() is IActionResult redirectGlobal)
            {
                return redirectGlobal;
            }

            if (!ModelState.IsValid)
            {
                return View(user);
            }

            _db.Users.Add(user);
            _db.SaveChanges();

            return RedirectToAction(nameof(Users));
        }

        public IActionResult EditUser(int id)
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            if (EnsureGlobalAdmin() is IActionResult redirectGlobal)
            {
                return redirectGlobal;
            }

            var user = _db.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditUser(User user)
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            if (EnsureGlobalAdmin() is IActionResult redirectGlobal)
            {
                return redirectGlobal;
            }

            if (!ModelState.IsValid)
            {
                return View(user);
            }

            _db.Users.Update(user);
            _db.SaveChanges();

            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteUser(int id)
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            if (EnsureGlobalAdmin() is IActionResult redirectGlobal)
            {
                return redirectGlobal;
            }

            var user = _db.Users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                var cards = _db.Cards.Where(c => c.UserId == id).ToList();
                if (cards.Count > 0)
                {
                    _db.Cards.RemoveRange(cards);
                }

                _db.Users.Remove(user);
                _db.SaveChanges();
            }

            return RedirectToAction(nameof(Users));
        }

        // --------------------- Налаштування застосунку -----------------

        [HttpGet]
        public IActionResult AppSettings()
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            if (EnsureGlobalAdmin() is IActionResult redirectGlobal)
            {
                return redirectGlobal;
            }

            var settings = SettingsManager.Load();

            // з міркувань безпеки пароль можна НЕ показувати в полі
            settings.ConfirmPassword = settings.GlobalAdminPassword;

            return View(settings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AppSettings(AppSettings model)
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            if (EnsureGlobalAdmin() is IActionResult redirectGlobal)
            {
                return redirectGlobal;
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // проста перевірка співпадіння паролів
            if (!string.Equals(model.GlobalAdminPassword, model.ConfirmPassword, StringComparison.Ordinal))
            {
                ModelState.AddModelError(nameof(model.ConfirmPassword), "Пароль і підтвердження пароля не співпадають.");
                return View(model);
            }

            // зберігаємо все в settings-app.json
            SettingsManager.Save(model);

            TempData["Message"] = "Налаштування (включно з логіном/паролем глобального адміністратора) збережено.";
            return RedirectToAction(nameof(AppSettings));
        }
    }
}
