using System;
using System.Linq;
using Domain.Entities;
using FlashCardMemory.Persistence.Data;
using FlashCardMemory.Web.Configuration;
using Microsoft.AspNetCore.Mvc;

namespace FlashCardMemory.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly FlashcardsDbContext _db;

        public AdminController(FlashcardsDbContext db)
        {
            _db = db;
        }

        // ================== ЛОГІН ГЛОБАЛЬНОГО АДМІНА ==================

        // GET: /Admin/Login
        public IActionResult Login(string? error = null)
        {
            ViewBag.Error = error;
            return View();
        }

        // POST: /Admin/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string login, string password)
        {
            var settings = SettingsManager.Load();

            if (login == settings.GlobalAdminLogin &&
                password == settings.GlobalAdminPassword)
            {
                // Успішний вхід – переходимо в CRUD Users
                return RedirectToAction(nameof(Users));
            }

            return RedirectToAction(nameof(Login), new { error = "Невірний логін або пароль." });
        }

        // ================== МЕНЮ АДМІНА ==================

        public IActionResult Index()
        {
            return View();
        }

        // ================== НАЛАШТУВАННЯ (JSON) ==================

        // GET: /Admin/AppSettings
        public IActionResult AppSettings()
        {
            var settings = SettingsManager.Load();
            ViewBag.Message = TempData["SettingsMessage"];
            ViewBag.Error = TempData["SettingsError"];
            return View(settings);
        }

        // POST: /Admin/AppSettings
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AppSettings(AppSettings model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                SettingsManager.Save(model);
                TempData["SettingsMessage"] = "Налаштування збережено у wwwroot/settings-app.json.";
            }
            catch (Exception ex)
            {
                TempData["SettingsError"] = "Помилка при збереженні: " + ex.Message;
            }

            return RedirectToAction(nameof(AppSettings));
        }

        // ================== USERS: GRID + CRUD ==================

        public IActionResult Users()
        {
            var users = _db.Users
                .OrderBy(u => u.Name)
                .ToList();

            return View(users);
        }

        public IActionResult CreateUser()
        {
            var user = new User();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateUser(User user)
        {
            if (!ModelState.IsValid)
                return View(user);

            _db.Users.Add(user);
            _db.SaveChanges();

            return RedirectToAction(nameof(Users));
        }

        public IActionResult EditUser(int id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditUser(User user)
        {
            if (!ModelState.IsValid)
                return View(user);

            var existing = _db.Users.FirstOrDefault(u => u.Id == user.Id);
            if (existing == null)
                return NotFound();

            existing.Name = user.Name;
            _db.SaveChanges();

            return RedirectToAction(nameof(Users));
        }

        public IActionResult DeleteUser(int id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        [HttpPost, ActionName("DeleteUser")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteUserConfirmed(int id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                _db.Users.Remove(user);
                _db.SaveChanges();
            }

            return RedirectToAction(nameof(Users));
        }
    }
}
