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

        // Список користувачів для вибору
        public IActionResult Index()
        {
            var users = _db.Users
                .OrderBy(u => u.Name)
                .ToList();

            return View(users);
        }

        [HttpPost]
        public IActionResult Select(int id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return NotFound();
            }

            _userSession.AppMode = AppMode.User;
            _userSession.CurrentUserId = user.Id;

            // Після вибору користувача йдемо до вибору режиму тренування
            return RedirectToAction("Options", "Training");
        }
    }
}
