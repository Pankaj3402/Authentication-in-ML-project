using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuthWebUI.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        // LOGIN PAGE
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // LOGIN POST
        [HttpPost]
        public IActionResult Login(LoginRequestModel login)
        {
            UserViewModel user = _userService.Login(login);

            if (user != null)
            {
                var claims = new List<Claim>()
                {
                    new Claim(ClaimTypes.Name, user.Name),
                    new Claim(ClaimTypes.Role,user.RoleName)
                };

                var ClaimsIdentity = new ClaimsIdentity(claims, "Batch33CookieScheme");

                var ClaimsPrinciple = new ClaimsPrincipal(ClaimsIdentity);

                //user will get login on browser
                HttpContext.SignInAsync("Batch33CookieScheme", ClaimsPrinciple);

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Login Failed");
            return View(login);
        }

        // REGISTER PAGE (GET)
        [HttpGet]
        public IActionResult Register()
        {
            var users = _userService.GetAllUsers();  // ✅ correct method
            return View(users);
        }

        // REGISTER POST
        [HttpPost]
        public IActionResult Register(UserViewModel user)
        {
            if (ModelState.IsValid)
            {
                _userService.Register(user);
                return RedirectToAction("Register");
            }

            var users = _userService.GetAllUsers();
            return View(users);
        }

        [HttpGet]
        public ViewResult AccessDenied()
        {
            return View();
        }

        [HttpGet]

        public IActionResult LogOut()
        {
            HttpContext.SignOutAsync("Batch33CookieScheme");

            return RedirectToAction("Index", "Home");
        }

    }
}