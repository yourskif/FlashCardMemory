using Domain.Entities;
using Domain.Services;
using FlashCardMemory.Persistence.Data;
using FlashCardMemory.Web.Configuration;
using FlashCardMemory.Web.Models;
using FlashCardMemory.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FlashCardMemory.Web.Controllers
{
    public class TrainingController : Controller
    {
        private const string FinishedViewName = "Finished";

        private readonly FlashcardsDbContext _db;
        private readonly IUserSession _userSession;

        public TrainingController(FlashcardsDbContext db, IUserSession userSession)
        {
            _db = db;
            _userSession = userSession;
        }

        /// <summary>
        /// Створює TrainingService з урахуванням:
        /// - режиму застосунку (User / Admin),
        /// - режиму тренування (All / ErrorsOnly / HardOnly / NewOnly),
        /// - коефіцієнта інтервалів (або з Settings, або factorOverride).
        /// </summary>
        private TrainingService CreateTrainingService(
            TrainingMode mode,
            double? factorOverride,
            out IList<Card> cards,
            out double usedFactor)
        {
            var query = _db.Cards.AsQueryable();

            // Якщо режим користувача і вибрано конкретного користувача –
            // тренуємось тільки по його картках
            if (_userSession.AppMode == AppMode.User && _userSession.CurrentUserId.HasValue)
            {
                var userId = _userSession.CurrentUserId.Value;
                query = query.Where(c => c.UserId == userId);
            }

            // Фільтрація за режимом тренування
            cards = mode switch
            {
                TrainingMode.All => query.ToList(),
                TrainingMode.ErrorsOnly => query.Where(c => c.ErrorCount > 0 && !c.IsHard).ToList(),
                TrainingMode.HardOnly => query.Where(c => c.IsHard).ToList(),
                TrainingMode.NewOnly => query.Where(c => c.Box == 0 && !c.IsHard).ToList(),
                _ => query.ToList()
            };

            // Базове значення коефіцієнта з налаштувань
            var settings = SettingsManager.Load();
            var baseFactor = settings.DefaultIntervalFactor;
            if (baseFactor <= 0)
            {
                baseFactor = 1.0;
            }

            // Якщо factorOverride передано і він коректний – використовуємо його
            usedFactor = factorOverride.HasValue && factorOverride.Value > 0
                ? factorOverride.Value
                : baseFactor;

            return new TrainingService(cards, usedFactor);
        }

        // /Training → /Training/Options
        public IActionResult Index() => RedirectToAction(nameof(Options));

        /// <summary>
        /// Вибір режиму тренування та коефіцієнта інтервалів.
        /// </summary>
        [HttpGet]
        public IActionResult Options()
        {
            ViewBag.SelectedMode = TrainingMode.All;

            // Потрібно, щоб кнопка "Назад" вела на Welcome, а не на Mode
            ViewBag.ReturnToWelcome =
                _userSession.AppMode == AppMode.User &&
                _userSession.CurrentUserId.HasValue;

            var settings = SettingsManager.Load();
            var factor = settings.DefaultIntervalFactor;
            if (factor <= 0)
            {
                factor = 1.0;
            }

            ViewBag.DefaultIntervalFactor = factor;

            return View();
        }

        /// <summary>
        /// Старт тренування для обраного режиму і коефіцієнта.
        /// </summary>
        [HttpGet]
        public IActionResult Start(TrainingMode mode = TrainingMode.All, double factor = 0)
        {
            // Для режиму користувача потрібен вибраний користувач
            if (_userSession.AppMode == AppMode.User && !_userSession.CurrentUserId.HasValue)
            {
                return RedirectToAction("Index", "Users");
            }

            var now = DateTime.Now;
            var service = CreateTrainingService(mode, factor, out _, out var usedFactor);
            var card = service.GetNextCard(now);

            ViewBag.Mode = mode;
            ViewBag.AppMode = _userSession.AppMode;
            ViewBag.IntervalFactor = usedFactor;

            if (card == null)
            {
                // Немає карток для показу
                return View(FinishedViewName);
            }

            ViewBag.ShowAnswer = false;
            return View("Card", card);
        }

        /// <summary>
        /// Показати відповідь для поточної картки.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ShowAnswer(int id, TrainingMode mode, double factor)
        {
            var card = _db.Cards.FirstOrDefault(c => c.Id == id);

            ViewBag.Mode = mode;
            ViewBag.AppMode = _userSession.AppMode;

            if (factor <= 0)
            {
                var settings = SettingsManager.Load();
                factor = settings.DefaultIntervalFactor;
                if (factor <= 0)
                {
                    factor = 1.0;
                }
            }

            ViewBag.IntervalFactor = factor;

            if (card == null)
            {
                return View(FinishedViewName);
            }

            ViewBag.ShowAnswer = true;
            return View("Card", card);
        }

        /// <summary>
        /// Обробка відповіді (Знаю / Не знаю) і перехід до наступної картки.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ProcessAnswer(int id, bool isCorrect, TrainingMode mode, double factor)
        {
            var now = DateTime.Now;

            var service = CreateTrainingService(mode, factor, out var cards, out var usedFactor);
            var card = cards.FirstOrDefault(c => c.Id == id);

            ViewBag.Mode = mode;
            ViewBag.AppMode = _userSession.AppMode;
            ViewBag.IntervalFactor = usedFactor;

            if (card == null)
            {
                return View(FinishedViewName);
            }

            service.ProcessAnswer(card, isCorrect, now);
            _db.SaveChanges();

            var next = service.GetNextCard(now);

            if (next == null)
            {
                return View(FinishedViewName);
            }

            ViewBag.ShowAnswer = false;
            return View("Card", next);
        }

        /// <summary>
        /// Скинути прогрес карток і почати тренування спочатку.
        /// - У режимі користувача: тільки картки поточного користувача.
        /// - У режимі адміністратора: всі картки.
        /// </summary>
        [HttpGet]
        public IActionResult ResetAndStart(TrainingMode mode = TrainingMode.All, double factor = 0)
        {
            var query = _db.Cards.AsQueryable();

            if (_userSession.AppMode == AppMode.User && _userSession.CurrentUserId.HasValue)
            {
                var userId = _userSession.CurrentUserId.Value;
                query = query.Where(c => c.UserId == userId);
            }

            var now = DateTime.Now;
            var cards = query.ToList();

            foreach (var c in cards)
            {
                c.Box = 0;
                c.ErrorCount = 0;
                c.NextShowTime = now;
                // IsHard не чіпаємо
            }

            _db.SaveChanges();

            return RedirectToAction(nameof(Start), new { mode, factor });
        }
    }
}
