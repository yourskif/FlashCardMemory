using FlashCardMemory.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlashCardMemory.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUserSession _userSession;

        public HomeController(IUserSession userSession)
        {
            _userSession = userSession;
        }

        // Завжди спочатку переходимо до вибору режиму застосунку
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Mode");
        }
    }
}
