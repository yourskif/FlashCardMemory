using System.Linq;
using Domain.Entities;
using FlashCardMemory.Persistence.Data;
using FlashCardMemory.Web.Models;
using FlashCardMemory.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlashCardMemory.Web.Controllers
{
    public class UsersController : Controller
    {
        private readonly FlashcardsDbContext _db;
        private readonly IUserSession _userSession;

        public UsersController(FlashcardsDbContext db, IUserSession userSession)
        {
            _db = db;
            _userSession = userSession;
        }

        /// <summary>
        /// Список користувачів для вибору (як і раніше).
        /// </summary>
        public IActionResult Index()
        {
            var users = _db.Users
                .OrderBy(u => u.Name)
                .ToList();

            return View(users);
        }

        /// <summary>
        /// Вибір користувача зі списку.
        /// Тепер ПІСЛЯ вибору не йдемо одразу в Training,
        /// а показуємо проміжну сторінку з кнопками:
        /// - Адмін-режим для цього користувача
        /// - Навчання
        /// (аналог вікна у WinForms).
        /// </summary>
        [HttpPost]
        public IActionResult Select(int id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return NotFound();
            }

            // Запам’ятовуємо вибраного користувача
            _userSession.AppMode = AppMode.User;
            _userSession.CurrentUserId = user.Id;

            // Переходимо на "вітальну" сторінку з двома кнопками
            return RedirectToAction(nameof(Welcome));
        }

        /// <summary>
        /// Вітальна сторінка після вибору користувача:
        /// показує ім’я і дві основні кнопки – Адмін-режим і Навчання.
        /// </summary>
        [HttpGet]
        public IActionResult Welcome()
        {
            if (!_userSession.CurrentUserId.HasValue)
            {
                // якщо з якоїсь причини немає користувача в сесії – назад до вибору
                return RedirectToAction(nameof(Index));
            }

            var userId = _userSession.CurrentUserId.Value;
            var user = _db.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                // користувача видалили – очищаємо сесію і назад до списку
                _userSession.CurrentUserId = null;
                return RedirectToAction(nameof(Index));
            }

            return View(user);
        }

        /// <summary>
        /// Перемикає застосунок у Адмін-режим ДЛЯ ПОТОЧНОГО користувача.
        /// Користувач отримує доступ до адмін-меню карток (тільки своїх),
        /// але НЕ стає глобальним адміністратором.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SwitchToUserAdmin()
        {
            if (!_userSession.CurrentUserId.HasValue)
            {
                return RedirectToAction(nameof(Index));
            }

            // Вмикаємо адмін-режим, але IsGlobalAdmin не чіпаємо.
            _userSession.AppMode = AppMode.Admin;

            // В адмін-меню методи використовують CurrentUserId,
            // тому операції (імпорт/експорт/очистка/скидання прогресу)
            // будуть стосуватись тільки цього користувача.
            return RedirectToAction("Cards", "Admin");
        }
    }
}
