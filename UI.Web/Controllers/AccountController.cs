using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UI.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService auth;

        public AccountController(IAuthService auth)
        {
            this.auth = auth;
        }

        [Authorize]
        // Profil ekranı
        public async Task<IActionResult> Index()
        {
            return View(await auth.GetProfileAsync(User));
        }

        public IActionResult Login() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto model)
        {
            if (ModelState.IsValid)
            {
                var reply = await auth.LoginAsync(model);
                if (reply.Succeeded)
                {
                    return RedirectToAction("index");
                }
                else if (reply.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Kullanıcı hesabınız geçici olarak kilitlenmiştir. Lütfen daha sonra tekrar deneyiniz.");
                }
                else if (reply.IsNotAllowed)
                {
                    ModelState.AddModelError(string.Empty, "Kullanıcı hesabınız aktif değildir. Lütfen yöneticiniz ile iletişime geçiniz.");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalıdır.");
                }
            }

            return View(model);
        }

        public IActionResult Register() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            if (ModelState.IsValid)
            {
                var reply = await auth.RegisterAsync(model);
                if (reply.Succeeded)
                {
                    return RedirectToAction("login");
                }
                foreach (var error in reply.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        [Authorize, HttpPost]
        public IActionResult Logout()
        {
            return RedirectToAction("login");
        }
    }
}
