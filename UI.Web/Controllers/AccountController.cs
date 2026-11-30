using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UI.Web.Controllers
{
    public class AccountController : Controller
    {
        [Authorize]
        // Profil ekranı
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login() => View();

        public IActionResult Register() => View();


        [Authorize, HttpPost]
        public IActionResult Logout()
        {
            return RedirectToAction("login");
        }
    }
}
