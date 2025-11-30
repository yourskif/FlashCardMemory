using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Domain.Entities;
using FlashCardMemory.Persistence.Data;
using FlashCardMemory.Web.Configuration;
using FlashCardMemory.Web.Models;
using FlashCardMemory.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FlashCardMemory.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly FlashcardsDbContext _db;
        private readonly IUserSession _userSession;

        private const string TempMessageKey = "Message";

        private static readonly JsonSerializerOptions CardJsonOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public AdminController(FlashcardsDbContext db, IUserSession userSession)
        {
            _db = db;
            _userSession = userSession;
        }

        // --------------------- Допоміжні перевірки ---------------------

        /// <summary>
        /// Доступ тільки для повноцінного адмін-режиму (AppMode.Admin).
        /// Використовується там, де потрібні глобальні можливості: Users, AppSettings тощо.
        /// </summary>
        private IActionResult? EnsureAdminMode()
        {
            if (_userSession.AppMode != AppMode.Admin)
            {
                return RedirectToAction("Index", "Mode");
            }

            return null;
        }

        /// <summary>
        /// Дозволяє:
        /// - або повний адмін-режим (AppMode.Admin),
        /// - або режим користувача (AppMode.User) з вибраним CurrentUserId.
        /// 
        /// Це відповідає WinForms-сценарію "Адмін-режим (мої картки)".
        /// </summary>
        private IActionResult? EnsureAdminOrPerUserAdmin()
        {
            if (_userSession.AppMode == AppMode.Admin)
            {
                return null;
            }

            if (_userSession.AppMode == AppMode.User && _userSession.CurrentUserId.HasValue)
            {
                return null;
            }

            return RedirectToAction("Index", "Mode");
        }

        private IActionResult? EnsureGlobalAdmin()
        {
            if (!_userSession.IsGlobalAdmin)
            {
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

            return View();
        }

        // --------------------- Вхід глобального адміністратора --------

        [HttpGet]
        public IActionResult GlobalLogin()
        {
            if (EnsureAdminMode() is IActionResult redirect)
            {
                return redirect;
            }

            if (_userSession.IsGlobalAdmin)
            {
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
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Невірний логін або пароль глобального адміністратора.");
            return View(model);
        }

        // --------------------- Картки (адмін або поточний користувач) --

        public IActionResult Cards()
        {
            if (EnsureAdminOrPerUserAdmin() is IActionResult redirect)
            {
                return redirect;
            }

            var query = _db.Cards.AsQueryable();

            // Якщо ми у режимі користувача – редагуємо тільки його картки
            if (_userSession.AppMode == AppMode.User && _userSession.CurrentUserId.HasValue)
            {
                int userId = _userSession.CurrentUserId.Value;
                query = query.Where(c => c.UserId == userId);
            }

            var cards = query
                .OrderBy(c => c.Id)
                .ToList();

            return View(cards);
        }

        // ---- Експорт / імпорт карток у JSON --------------------------

        [HttpGet]
        public IActionResult ExportCardsJson()
        {
            if (EnsureAdminOrPerUserAdmin() is IActionResult redirect)
            {
                return redirect;
            }

            var query = _db.Cards.AsQueryable();
            var currentUserId = _userSession.CurrentUserId;

            // Якщо є поточний користувач – експортуємо тільки його картки
            if (currentUserId.HasValue)
            {
                query = query.Where(c => c.UserId == currentUserId.Value);
            }

            var cardsToExport = query
                .OrderBy(c => c.Id)
                .Select(c => new CardJsonDto
                {
                    Word = c.Word,
                    Definition = c.Definition
                })
                .ToList();

            if (cardsToExport.Count == 0)
            {
                TempData[TempMessageKey] = "Немає карток для експорту.";
                return RedirectToAction(nameof(Cards));
            }

            var json = JsonSerializer.Serialize(cardsToExport, CardJsonOptions);
            var bytes = Encoding.UTF8.GetBytes(json);

            var fileName = currentUserId.HasValue
                ? $"cards-user-{currentUserId.Value}.json"
                : "cards.json";

            return File(bytes, "application/json", fileName);
        }

        [HttpGet]
        public IActionResult ImportCards()
        {
            if (EnsureAdminOrPerUserAdmin() is IActionResult redirect)
            {
                return redirect;
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ImportCards(IFormFile file)
        {
            if (EnsureAdminOrPerUserAdmin() is IActionResult redirect)
            {
                return redirect;
            }

            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError(string.Empty, "Будь ласка, оберіть JSON-файл з картками.");
                return View();
            }

            string json;
            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                json = reader.ReadToEnd();
            }

            CardJsonDto[]? imported;
            try
            {
                imported = JsonSerializer.Deserialize<CardJsonDto[]>(json);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Помилка розбору JSON: {ex.Message}");
                return View();
            }

            if (imported == null || imported.Length == 0)
            {
                ModelState.AddModelError(string.Empty, "У файлі немає карток.");
                return View();
            }

            var now = DateTime.UtcNow;
            var currentUserId = _userSession.CurrentUserId;
            var addedCount = 0;

            foreach (var dto in imported)
            {
                if (string.IsNullOrWhiteSpace(dto.Word) ||
                    string.IsNullOrWhiteSpace(dto.Definition))
                {
                    continue;
                }

                var card = new Card
                {
                    Word = dto.Word.Trim(),
                    Definition = dto.Definition.Trim(),
                    Box = 0,
                    NextShowTime = now,
                    ErrorCount = 0,
                    IsHard = false,
                    UserId = currentUserId
                };

                _db.Cards.Add(card);
                addedCount++;
            }

            if (addedCount == 0)
            {
                ModelState.AddModelError(string.Empty, "У файлі не знайшлось жодної коректної картки.");
                return View();
            }

            _db.SaveChanges();
            TempData[TempMessageKey] = $"Імпортовано {addedCount} карток.";
            return RedirectToAction(nameof(Cards));
        }

        // ---- Очистити всі картки (як у WinForms) ---------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearAllCards()
        {
            if (EnsureAdminOrPerUserAdmin() is IActionResult redirect)
            {
                return redirect;
            }

            var currentUserId = _userSession.CurrentUserId;
            var query = _db.Cards.AsQueryable();

            if (currentUserId.HasValue)
            {
                query = query.Where(c => c.UserId == currentUserId.Value);
            }

            var cards = query.ToList();
            if (cards.Count == 0)
            {
                TempData[TempMessageKey] = "Немає карток для видалення.";
                return RedirectToAction(nameof(Cards));
            }

            _db.Cards.RemoveRange(cards);
            _db.SaveChanges();

            TempData[TempMessageKey] = currentUserId.HasValue
                ? $"Видалено {cards.Count} карток поточного користувача."
                : $"Видалено {cards.Count} карток.";

            return RedirectToAction(nameof(Cards));
        }

        // ---- Скинути прогрес усіх карток ------------------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResetAllProgress()
        {
            if (EnsureAdminOrPerUserAdmin() is IActionResult redirect)
            {
                return redirect;
            }

            var currentUserId = _userSession.CurrentUserId;
            var query = _db.Cards.AsQueryable();

            if (currentUserId.HasValue)
            {
                query = query.Where(c => c.UserId == currentUserId.Value);
            }

            var cards = query.ToList();
            if (cards.Count == 0)
            {
                TempData[TempMessageKey] = "Немає карток для скидання прогресу.";
                return RedirectToAction(nameof(Cards));
            }

            var now = DateTime.UtcNow;

            foreach (var c in cards)
            {
                c.Box = 0;
                c.ErrorCount = 0;
                c.NextShowTime = now;
                // IsHard залишаємо як є – як і в WinForms
            }

            _db.SaveChanges();

            TempData[TempMessageKey] = currentUserId.HasValue
                ? $"Скинуто прогрес для {cards.Count} карток поточного користувача."
                : $"Скинуто прогрес для {cards.Count} карток.";

            return RedirectToAction(nameof(Cards));
        }

        // --------------------- CRUD по картках -------------------------

        public IActionResult CreateCard()
        {
            if (EnsureAdminOrPerUserAdmin() is IActionResult redirect)
            {
                return redirect;
            }

            var card = new Card
            {
                NextShowTime = DateTime.UtcNow,
                UserId = _userSession.CurrentUserId
            };

            return View(card);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateCard(Card card)
        {
            if (EnsureAdminOrPerUserAdmin() is IActionResult redirect)
            {
                return redirect;
            }

            if (!ModelState.IsValid)
            {
                return View(card);
            }

            // Якщо ми у режимі користувача – примусово прив'язуємо картку до нього
            if (_userSession.AppMode == AppMode.User && _userSession.CurrentUserId.HasValue)
            {
                card.UserId = _userSession.CurrentUserId.Value;
            }

            _db.Cards.Add(card);
            _db.SaveChanges();

            return RedirectToAction(nameof(Cards));
        }

        public IActionResult EditCard(int id)
        {
            if (EnsureAdminOrPerUserAdmin() is IActionResult redirect)
            {
                return redirect;
            }

            var card = _db.Cards.FirstOrDefault(c => c.Id == id);
            if (card == null)
            {
                return NotFound();
            }

            // У режимі користувача дозволяємо редагувати тільки свої картки
            if (_userSession.AppMode == AppMode.User && _userSession.CurrentUserId.HasValue &&
                card.UserId != _userSession.CurrentUserId.Value)
            {
                return Forbid();
            }

            return View(card);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditCard(Card card)
        {
            if (EnsureAdminOrPerUserAdmin() is IActionResult redirect)
            {
                return redirect;
            }

            if (!ModelState.IsValid)
            {
                return View(card);
            }

            if (_userSession.AppMode == AppMode.User && _userSession.CurrentUserId.HasValue &&
                card.UserId != _userSession.CurrentUserId.Value)
            {
                return Forbid();
            }

            _db.Cards.Update(card);
            _db.SaveChanges();

            return RedirectToAction(nameof(Cards));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCard(int id)
        {
            if (EnsureAdminOrPerUserAdmin() is IActionResult redirect)
            {
                return redirect;
            }

            var card = _db.Cards.FirstOrDefault(c => c.Id == id);
            if (card != null)
            {
                if (_userSession.AppMode == AppMode.User && _userSession.CurrentUserId.HasValue &&
                    card.UserId != _userSession.CurrentUserId.Value)
                {
                    return Forbid();
                }

                _db.Cards.Remove(card);
                _db.SaveChanges();
            }

            return RedirectToAction(nameof(Cards));
        }

        // --------------------- Користувачі (глобальний адмін) ----------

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

            var user = new User();
            return View(user);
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
                return redirectGlobal;   // <-- тут було зайве ')'
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!string.Equals(model.GlobalAdminPassword, model.ConfirmPassword, StringComparison.Ordinal))
            {
                ModelState.AddModelError(nameof(model.ConfirmPassword), "Пароль і підтвердження пароля не співпадають.");
                return View(model);
            }

            SettingsManager.Save(model);

            TempData[TempMessageKey] = "Налаштування (включно з логіном/паролем глобального адміністратора) збережено.";
            return RedirectToAction(nameof(AppSettings));
        }
    }
}
